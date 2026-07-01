using Applications.DTOs;
using Applications.Interfaces;
using Applications.Services;
using Common.Helpers;
using Common.Helpers.Models;
using Dapper;
using Domain.Constants;
using Domain.Entities;
using LIMS.Datasets;
using LIMS.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Text.Json;
using System.IO;

namespace LIMS.Controllers
{
    [Authorize]
    public class LaboratoryTestController : BaseController
    {
        private readonly ILaboratoryTestService _laboratoryTestService;
        private readonly ISampleService _sampleService;
        private readonly IProductTypeTemplateService _productTypeTemplateService;
        private readonly IUserService _userService;
        private readonly IEmailService _emailService;
        private readonly IReportService _reportService;
        private readonly IActivityLoggerService _activityLoggerService;
        private readonly ILabLocationService _labLocationService;
        private readonly IEquipmentService _equipmentService;
        private readonly IUnitOfMeasureService _unitOfMeasureService;
        private readonly ITestPropertyService _testPropertyService;
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _configuration;


        public LaboratoryTestController(ILaboratoryTestService laboratoryTestService, 
                                        ISampleService sampleService, 
                                        IProductTypeTemplateService productTypeTemplateService, 
                                        IUserService userService,
                                        IReportService reportService,
                                        IActivityLoggerService activityLoggerService,
                                        ILabLocationService labLocationService,
                                        IEquipmentService equipmentService,
                                        IUnitOfMeasureService unitOfMeasureService,
                                        ITestPropertyService testPropertyService,
                                        IWebHostEnvironment env,
                                        IConfiguration configuration)
        {
            _laboratoryTestService = laboratoryTestService;
            _sampleService = sampleService;
            _productTypeTemplateService = productTypeTemplateService;
            _userService = userService;
            _reportService = reportService;
            _activityLoggerService = activityLoggerService;
            _labLocationService = labLocationService;
            _equipmentService = equipmentService;
            _unitOfMeasureService = unitOfMeasureService;
            _testPropertyService = testPropertyService;
            _env = env;
            _configuration = configuration;
        }

        [Authorize(Policy = Permissions.LaboratoryTest.Add)]
        [Authorize(Policy = Permissions.LaboratoryTest.Edit)]
        public async Task<IActionResult> Upsert(Guid sampleId, int? labTestId = null)
        {
            var users = await _userService.GetUsers();
            var equipments = await _equipmentService.GetAll(e => e.EquipStatusId == 1);
            var unitOfMeasures = await _unitOfMeasureService.GetAll(e => e.UnitOfMeasureType == "Service Hour");
            var testProperties = await _testPropertyService.GetAll(includeProperties:"TestPropertyMethod");

            if (users != null)
            {
                ViewBag.Certifiers = users.Where(u => u.Role!.RoleName == "Certifier").OrderBy(u => u.FullName).ToList();
                ViewBag.Approvers = users.Where(u => u.Role!.RoleName == "Approver").OrderBy(u => u.FullName).ToList();
                ViewBag.Testers = users.Where(u => u.Role!.RoleName == "Tester").OrderBy(u => u.FullName).ToList();
            }

            if (equipments != null)
            {
                ViewBag.Equipments = equipments.OrderBy(e => e.Name).ToList();
            }

            if (unitOfMeasures != null)
            {
                ViewBag.UnitOfMeasures = unitOfMeasures.OrderBy(u => u.UnitOfMeasureName).ToList();
            }

            if (testProperties != null)
            {
                ViewBag.TestProperties = testProperties.OrderBy(t => t.TestPropertyName).ToList();
            }
            
            // Edit lab test
            if (labTestId.HasValue && labTestId.Value != 0)
            {
                //var labTest = await _laboratoryTestService.Get(lt => lt.LabTestId == labTestId);
                var labTest = await _laboratoryTestService.Get((int)labTestId);

                return View(labTest);
            }

            // Creating new lab test
            var sample = await _sampleService.GetSample(sampleId);
            if (sample == null)
                return NotFound("Sample not found.");

            var testResults = await GetTemplateByProductType(sample.Product?.ProductTypeId);

            var labTestDto = new LaboratoryTestDto
            {
                SampleId = sampleId,
                Sample = sample,
                TestResults = testResults,
                DateReceived = sample.DateReceived ?? DateTime.Now,
            };

            return View(labTestDto);
        }

        [Authorize(Policy = Permissions.LaboratoryTest.Add)]
        [Authorize(Policy = Permissions.LaboratoryTest.Edit)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Save(LaboratoryTestDto labTestDto)
        {
            if (!ModelState.IsValid)
                return ValidationErrorResponse();

            var labLocationId = User.GetLabLocationId();
            if (!labLocationId.HasValue)
                return BadRequest("Lab Location ID is missing.");

            var labLocation = await _labLocationService.Get(l => l.LabLocationId == labLocationId.Value);
            if (labLocation == null)
                return BadRequest("Lab Location not found.");

            bool isEdit = labTestDto.LabTestId > 0;

            // Save or update
            var savedDto = isEdit
                ? await _laboratoryTestService.Update(labTestDto)
                : await _laboratoryTestService.Save(labTestDto, labLocation.Code);

            // Reload the complete record from the database
            var data = await _laboratoryTestService.Get(savedDto.LabTestId);

            return Json(new
            {
                success = true,
                message = isEdit
                    ? "Laboratory Test updated successfully."
                    : "Laboratory Test added successfully.",
                data,
                isEdit
            });
        }

        [Authorize(Policy = Permissions.LaboratoryTest.View)]
        public async Task<IActionResult> Details(int labTestId, bool archived = false)
        {
            ViewBag.ReturnUrl = Request.Headers["Referer"].ToString();
            ViewBag.LabTestId = labTestId;
            ViewBag.Archived = archived;

            var userId = int.Parse(User.GetUserId() ?? "0");
            var role = User.GetUserRole();
            var users = await _userService.GetUsers();
            var oicApprovers = users
                .Where(u => u.Role!.RoleName == "OIC")
                .OrderBy(u => u.FullName)
                .ToList();

            var labTest = await _laboratoryTestService.Get(labTestId, archived, false);
            if (labTest == null)
                return NotFound();

            var vm = new LaboratoryTestDetailsVM
            {
                LaboratoryTest = labTest,
                UserRole = role,
                isRequester = userId == labTest.Sample.ChainOfCustody.CreatedBy,
                OICApprovers = oicApprovers
            };

            return View(vm);
        }

        [HttpGet]
        public async Task<IActionResult> GetLabTestData(int labTestId, bool archived = false)
        {
            var userId = int.Parse(User.GetUserId() ?? "0");
            var role = User.GetUserRole();
            var users = await _userService.GetUsers();

            var oicApprovers = users
                .Where(u => u.Role!.RoleName == "OIC")
                .OrderBy(u => u.FullName)
                .ToList();

            var labTest = await _laboratoryTestService.Get(labTestId, archived, false);
            if (labTest == null)
                return NotFound();

            var vm = new LaboratoryTestDetailsVM
            {
                LaboratoryTest = labTest,
                UserRole = role,
                isRequester = userId == labTest.Sample.ChainOfCustody.CreatedBy,
                OICApprovers = oicApprovers
            };

            return Json(vm);
        }

        [HttpGet]
        public async Task<IActionResult> GetApproversImages(int labTestId, bool archived = false)
        {
            var userId = int.Parse(User.GetUserId() ?? "0");
            var role = User.GetUserRole();

            var approverImages = await _laboratoryTestService.GetApproverImagesAsync(labTestId, archived);
            if (approverImages == null)
                return NotFound();

            var vm = new UserImagesVM
            {
                ApproversImages = approverImages
            };

            return Ok(vm);
        }

        [Authorize(Policy = Permissions.LaboratoryTest.Edit)]
        [Authorize(Roles = $"{RoleNames.Certifier},{RoleNames.Approver},{RoleNames.OIC}")]
        [HttpPost]
        public async Task<IActionResult> Return(int labTestId, string? remarks)
        {

            var result = await _laboratoryTestService.ReturnLabTest(labTestId, remarks);
            var data = await _laboratoryTestService.Get(labTestId);
            return Json(new { success = result, message = "Laboratory Test returned successfully.", data});
        }

        [Authorize(Policy = Permissions.LaboratoryTest.Edit)]
        [Authorize(Roles = RoleNames.Tester)]
        [HttpPost]
        public async Task<IActionResult> UpdateRemarks(int labTestId, string? remarks)
        {
            var data = await _laboratoryTestService.Get(labTestId);
            data.Remarks = remarks;

            var result = await _laboratoryTestService.Update(data);

            return Json(new { success = result, message = "Laboratory Test updated successfully.", result });
        }

        [Authorize(Policy = Permissions.LaboratoryTest.View)]
        [Authorize(Roles = RoleNames.Admin)]
        [HttpPost]  
        public async Task<IActionResult> Archive(int labTestId, List<int>? labTestIds)
        {
            var result = await _laboratoryTestService.ArchiveLabTest(labTestId);
            return Json(new { success = result, message = "Laboratory Test archived successfully." });
        }

        [Authorize(Policy = Permissions.LaboratoryTest.View)]
        [Authorize(Roles = RoleNames.Admin)]
        [HttpPost]  
        public async Task<IActionResult> ArchiveMultiple([FromBody] List<int> labTestIds)
        {
            var result = await _laboratoryTestService.ArchiveLabTests(labTestIds);
            return Json(new { success = result, message = "Laboratory Tests archived successfully." });
        }

        [Authorize(Policy = Permissions.LaboratoryTest.View)]
        [Authorize(Roles = RoleNames.Admin)]
        [HttpPost]  
        public async Task<IActionResult> Unarchive(int labTestId, List<int>? labTestIds)
        {
            var result = await _laboratoryTestService.UnarchiveLabTest(labTestId);
            return Json(new { success = result, message = "Laboratory Test unarchived successfully." });
        }

        [Authorize(Policy = Permissions.LaboratoryTest.View)]
        [Authorize(Roles = RoleNames.Admin)]
        [HttpPost]  
        public async Task<IActionResult> UnarchiveMultiple([FromBody] List<int> labTestIds)
        {
            var result = await _laboratoryTestService.UnarchiveLabTests(labTestIds);
            return Json(new { success = result, message = "Laboratory Tests unarchived successfully." });
        }
            
        [Authorize(Policy = Permissions.LaboratoryTest.Edit)]
        [Authorize(Roles = RoleNames.Certifier)]
        [HttpPost]
        public async Task<IActionResult> Certify(int labTestId)
        {
            var result = await _laboratoryTestService.CertifyLabTest(labTestId);
            var data = await _laboratoryTestService.Get(labTestId);
            return Json(new 
            { 
                success = result, 
                message = "Laboratory Test certified successfully.",
                data
            });
        }

        [Authorize(Policy = Permissions.LaboratoryTest.Edit)]
        [Authorize(Roles = $"{RoleNames.Approver},{RoleNames.OIC}")]
        [HttpPost]
        public async Task<IActionResult> Approve(int labTestId)
        {
            var userRole = User.GetUserRole();

            bool result;

            if (userRole == RoleNames.OIC)
            {
                result = await _laboratoryTestService.OICApproveLabTest(labTestId);
            }
            else
            {
                result = await _laboratoryTestService.ApproveLabTest(labTestId);
            }

            var data = await _laboratoryTestService.Get(labTestId);

            return Json(new 
            { 
                success = result, 
                message = "Laboratory Test approved successfully.",
                data
            });
        }

        [Authorize(Policy = Permissions.LaboratoryTest.Edit)]
        [Authorize(Roles = RoleNames.Certifier)]
        [HttpPost]
        public async Task<IActionResult> AssignOIC(int oicApproverId, int labTestId, string? remarks)
        {
            var result = await _laboratoryTestService.AssignOICLabTest(oicApproverId, labTestId, remarks);
            var data = await _laboratoryTestService.Get(labTestId);

            return Json(new 
            { 
                success = result, 
                message = "Laboratory assigned OIC Approver successfully.",
                data
            });
        }

        [HttpPost]
        public async Task<IActionResult> Print([FromBody] LaboratoryTestDto? labTest)
        {
            var userId = int.Parse(User.GetUserId() ?? "0");
            var role = User.GetUserRole();

            if (labTest == null)
                return BadRequest("No data received for printing.");

            string reportPath = Path.Combine(Directory.GetCurrentDirectory(), "Reports", "LabTestReport.rdlc");
            if (!System.IO.File.Exists(reportPath))
                return NotFound("Report template not found.");

            if (role == RoleNames.Client)
            {
                if (userId != labTest.Sample.ChainOfCustody.CreatedBy)
                {
                    return BadRequest("You are not allowed to Print!");
                }
            }

            if (labTest.IsArchived)
                return BadRequest("This laboratory test report has been archived and cannot be printed.");

            if (!labTest.IsApproved)
                return BadRequest("This laboratory test report has not been approved yet and cannot be printed.");

            try
            {
                var ds = await BuildLabReportDataSet(labTest);
                var pdfBytes = await _reportService.GenerateReportAsync(reportPath, ds);

                Response.Headers.Add("Content-Disposition", $"inline; filename=LabTest_{labTest.LabTestId}.pdf");
                await _activityLoggerService.LogInfoAsync("LaboratoryTest/Print", $"Print Lab Test Report Number {labTest.LTRNumber}");

                return File(pdfBytes, "application/pdf");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Failed to generate report: {ex.Message}");
            }
        }

        [HttpPost]
        public async Task<IActionResult> SendEmailLabTest([FromBody] LaboratoryTestDto labTest)
        {
            try
            {
                var createdResult = await _laboratoryTestService.SendEmailLabTestCreated(labTest);
                if (!createdResult.IsSuccess)
                {
                    return Json(new
                    {
                        success = false,
                        message = $"Failed to send 'Lab Test Created' email: {createdResult.Message}"
                    });
                }

                var certifyResult = await _laboratoryTestService.SendEmailLabTestToCertify(labTest);
                if (!certifyResult.IsSuccess)
                {
                    return Json(new
                    {
                        success = false,
                        message = $"Failed to send 'Lab Test To Certify' email: {certifyResult.Message}"
                    });
                }

                return Json(new
                {
                    success = true,
                    message = "Laboratory Test saved and email sent successfully."
                });
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = $"Failed to send email: {ex.Message}"
                });
            }
        }

        [HttpPost]
        public async Task<IActionResult> SendEmailReturn([FromBody] LaboratoryTestDto labTest)
        {
            try
            {
                var returnToTesterResult = await _laboratoryTestService.SendEmailLabTestReturnedToTester(labTest);
                if (!returnToTesterResult.IsSuccess)
                {
                    return Json(new
                    {
                        success = false,
                        message = $"Failed to send 'Lab Test Returned' email: {returnToTesterResult.Message}"
                    });
                }

                if (labTest.IsCertified) // Notify certifier if it is returned from approver
                {
                    var returnToCertifierResult = await _laboratoryTestService.SendEmailLabTestReturnedToCertifier(labTest);
                    if (!returnToCertifierResult.IsSuccess)
                    {
                        return Json(new
                        {
                            success = false,
                            message = $"Failed to send 'Lab Test Returned' email: {returnToCertifierResult.Message}"
                        });
                    }
                }

                return Json(new
                {
                    success = true,
                    message = "Laboratory Test Returned and email sent successfully."
                });
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = $"Failed to send email: {ex.Message}"
                });
            }
        }

        [HttpPost]
        public async Task<IActionResult> SendEmailCertify([FromBody] LaboratoryTestDto labTest)
        {
            try
            {
                var certifiedResult = await _laboratoryTestService.SendEmailLabTestCertified(labTest);
                if (!certifiedResult.IsSuccess)
                {
                    return Json(new
                    {
                        success = false,
                        message = $"Failed to send 'Lab Test Certified' email: {certifiedResult.Message}"
                    });
                }

                var approveResult = await _laboratoryTestService.SendEmailLabTestToApprove(labTest);
                if (!approveResult.IsSuccess)
                {
                    return Json(new
                    {
                        success = false,
                        message = $"Failed to send 'Lab Test To Approve' email: {approveResult.Message}"
                    });
                }

                return Json(new
                {
                    success = true,
                    message = "Laboratory Test certified and email sent successfully."
                });
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = $"Failed to send email: {ex.Message}"
                });
            }
        }
        [HttpPost]
        public async Task<IActionResult> SendEmailAssignOIC([FromBody] LaboratoryTestDto labTest)
        {
            try
            {
                var oicApproveResult = await _laboratoryTestService.SendEmailLabTestToOICApprove(labTest);
                if (!oicApproveResult.IsSuccess)
                {
                    return Json(new
                    {
                        success = false,
                        message = $"Failed to send 'Lab Test Assigned OIC' email: {oicApproveResult.Message}"
                    });
                }

                return Json(new
                {
                    success = true,
                    message = "Laboratory Test OIC assigned and email sent successfully."
                });
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = $"Failed to send email: {ex.Message}"
                });
            }
        }

        [HttpPost]
        public async Task<IActionResult> SendEmailResubmit([FromBody] LaboratoryTestDto labTest)
        {
            try
            {
                var resubmittedResult = await _laboratoryTestService.SendEmailLabTestResubmit(labTest);
                if (!resubmittedResult.IsSuccess)
                {
                    return Json(new
                    {
                        success = false,
                        message = $"Failed to send 'Lab Test Re-submitted' email: {resubmittedResult.Message}"
                    });
                }

                return Json(new
                {
                    success = true,
                    message = "Laboratory Test Re-submitted and email sent successfully."
                });
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = $"Failed to send email: {ex.Message}"
                });
            }
        }

        [HttpPost]
        public async Task<IActionResult> SendEmailApprove([FromBody] LaboratoryTestDto labTest)
        {
            try
            {
                var result = await _laboratoryTestService.SendEmailLabTestApproved(labTest);
                if (!result.IsSuccess)
                {
                    return Json(new
                    {
                        success = false,
                        message = $"Failed to send 'Lab Test Approved' email: {result.Message}"
                    });
                }

                return Json(new
                {
                    success = true,
                    message = "Laboratory Test approved and email sent successfully."
                });
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = $"Failed to send email: {ex.Message}"
                });
            }
        }

        private async Task<List<TestResultDto>> GetTemplateByProductType(int? productTypeId)
        {
            var properties = await _productTypeTemplateService.GetAll(p => p.ProductTypeId == productTypeId, includeProperties: "ProductType,TestProperty,TestProperty.TestPropertyMethod,TestProperty.TestPropertyCategory");

            if (properties != null)
            {
                return properties
                    .Select(p => new TestResultDto
                    {
                        RowNumber = p.RowNumber,
                        TestPropertyId = p.TestProperty.TestPropertyId,
                        TestProperty = p.TestProperty,
                        TestSpecification = string.Empty,
                        Result = string.Empty
                    })
                    .OrderBy(p => p.RowNumber)
                    .ToList();
            }

            return new List<TestResultDto>();
        }

        private async Task<DataSet> BuildLabReportDataSet(LaboratoryTestDto labTest)
        {
            var userId = labTest.Sample.ChainOfCustody.CreatedBy;
            var user = await _userService.GetUser(userId);

            var labLocation = await _labLocationService.Get(l => l.LabLocationId == user.LabLocationId);

            var ds = new LaboratoryTestDs();

            var labLocationLogo = ds.LabLocation.NewLabLocationRow();

            if (!string.IsNullOrEmpty(labLocation.LogoPath))
            {
                var basePath = (_configuration["FileStorage:FileServer"] ?? "").TrimEnd('\\', '/');
                var urlPrefix = (_configuration["FileStorage:UrlPrefix"] ?? "").TrimEnd('/');

                var relative = labLocation.LogoPath
                    .Replace(urlPrefix, "")
                    .TrimStart('/', '\\')
                    .Replace('/', '\\');

                var fullPath = Path.Combine(basePath, relative);

                if (System.IO.File.Exists(fullPath))
                {
                    labLocationLogo.Logo = System.IO.File.ReadAllBytes(fullPath);
                }
            }
            else
            {
                labLocationLogo.Logo = null; 
            }

            ds.LabLocation.AddLabLocationRow(labLocationLogo);

            // Laboratory Tests
            var labTestTable = ds.LaboratoryTest.NewLaboratoryTestRow();
            labTestTable.LTRNumber = labTest.LTRNumber;
            labTestTable.DateReceived = labTest.DateReceived;
            labTestTable.DateTested = labTest.DateTested;
            labTestTable.BargeNumber = labTest.BargeNumber;
            labTestTable.Remarks = labTest.Remarks;
            labTestTable.DateCertified = labTest.DateCertified ?? DateTime.MinValue;
            labTestTable.DateApproved = labTest.DateApproved ?? DateTime.MinValue;
            labTestTable["DateOICApproved"] =labTest.DateOICApproved ?? (object)DBNull.Value;

            ds.LaboratoryTest.AddLaboratoryTestRow(labTestTable);

            // Sample
            var sampleTable = ds.Sample.NewSampleRow();
            sampleTable.SampleSource = labTest.Sample.SampleSource;
            sampleTable.SampledDate = labTest.Sample.SampledDate;
            sampleTable.Quantity = labTest.Sample.Quantity;
            sampleTable.Notes = labTest.Sample.Notes;
            ds.Sample.AddSampleRow(sampleTable);

            // Product
            var productTable = ds.Product.NewProductRow();
            productTable.ProductCode = labTest.Sample.Product.ProductCode;
            productTable.ProductName = labTest.Sample.Product.ProductName;
            ds.Product.AddProductRow(productTable);

            //Client
            var clientTable = ds.Client.NewClientRow();
            clientTable.ClientName = labTest.Sample.ChainOfCustody?.Client?.ClientName ?? string.Empty;
            clientTable.ClientAddress = labTest.Sample.ChainOfCustody?.Client?.ClientAddress ?? string.Empty;
            clientTable.ContactPerson = labTest.Sample.ChainOfCustody?.Client?.ContactPerson ?? string.Empty;
            clientTable.ClientType = labTest.Sample.ChainOfCustody?.Client?.ClientType ?? string.Empty;
            clientTable.PhoneNo = labTest.Sample.ChainOfCustody?.Client?.PhoneNo ?? string.Empty;
            clientTable.FaxNo = labTest.Sample.ChainOfCustody?.Client?.FaxNo ?? string.Empty;
            ds.Client.AddClientRow(clientTable);

            // TestedBy
            var testedByTable = ds.TestedBy.NewTestedByRow();
            testedByTable.FirstName = labTest.TestedBy?.FirstName ?? string.Empty;
            testedByTable.MiddleInitial = labTest.TestedBy?.MiddleInitial ?? string.Empty;
            testedByTable.LastName = labTest.TestedBy?.LastName ?? string.Empty;
            testedByTable.PRCLicenseNo = labTest.TestedBy?.PRCLicenseNo ?? string.Empty;
            testedByTable.FullName = labTest.TestedBy?.FullName ?? string.Empty;
            testedByTable.PRCSeal = labTest.TestedBy?.PRCSealImage;
            testedByTable.ESignature = labTest.TestedBy?.ESignature;
            ds.TestedBy.AddTestedByRow(testedByTable);

            // CertifiedBy
            var certifiedByTable = ds.CertifiedBy.NewCertifiedByRow();
            certifiedByTable.FirstName = labTest.CertifiedBy?.FirstName ?? string.Empty;
            certifiedByTable.MiddleInitial = labTest.CertifiedBy?.MiddleInitial ?? string.Empty;
            certifiedByTable.LastName = labTest.CertifiedBy?.LastName ?? string.Empty;
            certifiedByTable.PRCLicenseNo = labTest.CertifiedBy?.PRCLicenseNo ?? string.Empty;
            certifiedByTable.FullName = labTest.CertifiedBy?.FullName ?? string.Empty;
            certifiedByTable.PRCSeal = labTest.CertifiedBy?.PRCSealImage;
            certifiedByTable.ESignature = labTest.CertifiedBy?.ESignature;
            ds.CertifiedBy.AddCertifiedByRow(certifiedByTable);

            // ApprovedBy
            var approvedByTable = ds.ApprovedBy.NewApprovedByRow();
            approvedByTable.FirstName = labTest.ApprovedBy?.FirstName ?? string.Empty;
            approvedByTable.MiddleInitial = labTest.ApprovedBy?.MiddleInitial ?? string.Empty;
            approvedByTable.LastName = labTest.ApprovedBy?.LastName ?? string.Empty;
            approvedByTable.PRCLicenseNo = labTest.ApprovedBy?.PRCLicenseNo ?? string.Empty;
            approvedByTable.FullName = labTest.ApprovedBy?.FullName ?? string.Empty;
            approvedByTable.PRCSeal = labTest.ApprovedBy?.PRCSealImage;
            
            if (labTest.IsOICApproved)
            {
                approvedByTable.ESignature = labTest.OICApprovedBy?.ESignature; // Set OIC approver signature
            }
            else
            {
                approvedByTable.ESignature = labTest.ApprovedBy?.ESignature;
            }


            ds.ApprovedBy.AddApprovedByRow(approvedByTable);

            // OICApprovedBy
            var oicApprovedByTable = ds.OICApprovedBy.NewOICApprovedByRow();
            oicApprovedByTable.FirstName = labTest.OICApprovedBy?.FirstName ?? string.Empty;
            oicApprovedByTable.MiddleInitial = labTest.OICApprovedBy?.MiddleInitial ?? string.Empty;
            oicApprovedByTable.LastName = labTest.OICApprovedBy?.LastName ?? string.Empty;
            oicApprovedByTable.PRCLicenseNo = labTest.OICApprovedBy?.PRCLicenseNo ?? string.Empty;
            oicApprovedByTable.FullName = labTest.OICApprovedBy?.FullName ?? string.Empty;
            oicApprovedByTable.PRCSeal = labTest.OICApprovedBy?.PRCSealImage;
            oicApprovedByTable.ESignature = labTest.OICApprovedBy?.ESignature;
            ds.OICApprovedBy.AddOICApprovedByRow(oicApprovedByTable);

            // TestResults
            foreach (var result in labTest.TestResults)
            {
                var resultTable = ds.TestResults.NewTestResultsRow();
                resultTable.RowNumber = result.RowNumber;
                resultTable.TestProperty = result.TestProperty?.TestPropertyName;
                resultTable.TestMethod = result.TestProperty?.TestPropertyMethod?.TestPropertyMethodName;
                resultTable.TestSpecification = result.TestSpecification;
                resultTable.Result = result.Result;
                ds.TestResults.AddTestResultsRow(resultTable);
            }

            var nothingTable = ds.TestResults.NewTestResultsRow();
            nothingTable.RowNumber = 100;
            nothingTable.TestProperty = "--------- Nothing Follows ----------";
            nothingTable.TestMethod = string.Empty;
            nothingTable.TestSpecification = string.Empty;
            nothingTable.Result = string.Empty;
            ds.TestResults.AddTestResultsRow(nothingTable);

            return ds;
        }
    }
}
