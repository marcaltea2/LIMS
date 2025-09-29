using Applications.DTOs;
using Applications.Interfaces;
using Common.Helpers;
using Common.Helpers.Models;
using Domain.Constants;
using LIMS.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LIMS.Controllers
{
    [Authorize]
    public class LaboratoryTestController : BaseController
    {
        private readonly ILaboratoryTestService _laboratoryTestService;
        private readonly ISampleService _sampleService;
        private readonly IProductTypeTemplateService _productTypeTemplateService;
        private readonly IUserService _userService;

        public LaboratoryTestController(ILaboratoryTestService laboratoryTestService, 
                                        ISampleService sampleService, 
                                        IProductTypeTemplateService productTypeTemplateService, 
                                        IUserService userService)
        {
            _laboratoryTestService = laboratoryTestService;
            _sampleService = sampleService;
            _productTypeTemplateService = productTypeTemplateService;
            _userService = userService;
        }

        [Authorize(Policy = Permissions.LaboratoryTest.Add)]
        [Authorize(Policy = Permissions.LaboratoryTest.Edit)]
        public async Task<IActionResult> Upsert(Guid sampleId, int? labTestId = null)
        {
            var users = await _userService.GetUsers();

            if (users != null)
            {
                ViewBag.Certifiers = users.Where(u => u.Role!.RoleName == "Certifier").OrderBy(u => u.FullName).ToList();
                ViewBag.Approvers = users.Where(u => u.Role!.RoleName == "Approver").OrderBy(u => u.FullName).ToList();
            }
            
            if (labTestId.HasValue && labTestId.Value != 0)
            {
                var labTest = await _laboratoryTestService.Get(lt => lt.LabTestId == labTestId);
                return View(labTest);
            }

            // Creating new lab test
            var sample = await _sampleService.Get(s => s.SampleId == sampleId);
            if (sample == null)
                return NotFound("Sample not found.");

            var testResults = await GetTemplateByProductType(sample.Product?.ProductTypeId);

            var labTestDto = new LaboratoryTestDto
            {
                SampleId = sampleId,
                Sample = sample,
                TestResults = testResults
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

            var dto = labTestDto;

            bool isEdit = dto.LabTestId > 0;

            dto = isEdit
                ? await _laboratoryTestService.Update(dto)
                : await _laboratoryTestService.Save(dto);

            return Json(new
            {
                success = true,
                message = isEdit ? "Laboratory Test updated successfully." : "Laboratory Test added successfully.",
            });
        }

        [Authorize(Policy = Permissions.LaboratoryTest.View)]
        public async Task<IActionResult> Details(int labTestId, bool archived = false)
        {
            ViewBag.ReturnUrl = Request.Headers["Referer"].ToString();

            var role = User.GetUserRole();
            var labTest = await _laboratoryTestService.Get(lt => lt.LabTestId == labTestId, archived);

            if (labTest == null)
                return NotFound();

            var vm = new LaboratoryTestDetailsVM
            {
                LaboratoryTest = labTest,
                UserRole = role
            };

            return View(vm);
        }

        [Authorize(Policy = Permissions.LaboratoryTest.View)]
        [Authorize(Roles = RoleNames.Admin)]
        [HttpPost]
        public async Task<IActionResult> Archive(int labTestId)
        {
            var result = await _laboratoryTestService.ArchiveLabTest(labTestId);
            return Json(new { success = result, message = "Laboratory Test archived successfully." });
        }

        [Authorize(Policy = Permissions.LaboratoryTest.Edit)]
        [Authorize(Roles = RoleNames.Certifier)]
        [HttpPost]
        public async Task<IActionResult> Certify(int labTestId)
        {
            var result = await _laboratoryTestService.CertifyLabTest(labTestId);
            return Json(new { success = result, message = "Laboratory Test certified successfully." });
        }

        [Authorize(Policy = Permissions.LaboratoryTest.Edit)]
        [Authorize(Roles = RoleNames.Approver)]
        [HttpPost]
        public async Task<IActionResult> Approve(int labTestId)
        {
            var result = await _laboratoryTestService.ApproveLabTest(labTestId);
            return Json(new { success = result, message = "Laboratory Test approved successfully." });
        }

        private async Task<List<TestResultDto>> GetTemplateByProductType(int? productTypeId)
        {
            var properties = await _productTypeTemplateService.GetAll(p => p.ProductTypeId == productTypeId, includeProperties:"ProductType,TestProperty");

            if (properties != null)
            {
                return properties
                    .Select(p => new TestResultDto
                    {
                        RowNumber = p.RowNumber,
                        TestProperty = p.TestProperty.PropertyName,
                        TestMethod = p.TestProperty.TestMethod,
                        TestSpecification = string.Empty,
                        Result = string.Empty
                    })
                    .OrderBy(p => p.RowNumber)
                    .ToList();
            }

            return new List<TestResultDto>();
        }
    }
}
