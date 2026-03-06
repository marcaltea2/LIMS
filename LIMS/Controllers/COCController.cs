using Applications.DTOs;
using Applications.Factories;
using Applications.Interfaces;
using Common.Helpers;
using Common.Helpers.Models;
using Domain.Constants;
using LIMS.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace LIMS.Controllers
{
    [Authorize(Roles = RoleNames.Client)]
    public class COCController : BaseController
    {
        private readonly IChainOfCustodyService _chainOfCustodyService;
        private readonly IClientService _clientService;
        private readonly IProductService _productService;
        private readonly ITestPropertyCategoryService _testPropertyCategory;
        private readonly ILabLocationService _labLocationService;
        private readonly IProductTypeService _productTypeService;
        private readonly IUserService _userService;
        private readonly IUnitOfMeasureService _unitOfMeasureService;
        private ChainOfCustodyVM _model = new ChainOfCustodyVM();

        public COCController(IChainOfCustodyService chainOfCustodyService, IClientService clientService, IProductService productService, ITestPropertyCategoryService testPropertyCategory, ILabLocationService labLocationService, IUserService userService, IProductTypeService productTypeService, IUnitOfMeasureService unitOfMeasureService)
        {
            _chainOfCustodyService = chainOfCustodyService;
            _clientService = clientService;
            _productService = productService;
            _testPropertyCategory = testPropertyCategory;
            _labLocationService = labLocationService;
            _userService = userService;
            _productTypeService = productTypeService;
            _unitOfMeasureService = unitOfMeasureService;
        }

        [Authorize(Policy = Permissions.ChainOfCustody.View)]
        public IActionResult Index()
        {
            return View();
        }

        [Authorize(Policy = Permissions.ChainOfCustody.View)]
        [HttpGet]
        public async Task<IActionResult> GetCOCs()
        {
            var today = DateTime.Today;

            var clientId = User.GetClientId();
            var chainOfCustodies = await _chainOfCustodyService.GetAll((int)clientId!) ?? new List<ChainOfCustodyDto>();

            var result = chainOfCustodies
                            .OrderByDescending(c =>
                                c.ModifiedDate.HasValue && c.ModifiedDate.Value.Date == today
                                    ? 3
                                    : c.CreatedDate.Date == today
                                        ? 2
                                        : 1)
                            .ThenByDescending(c =>
                                c.ModifiedDate.HasValue && c.ModifiedDate.Value.Date == today
                                    ? c.ModifiedDate
                                    : c.CreatedDate.Date == today
                                        ? c.CreatedDate
                                        : null)
                            .ThenByDescending(c => c.COCNumber)
                            .Select(c => new ChainOfCustodyListVM
                            {
                                COCId = c.COCId,
                                COCNumber = c.COCNumber,
                                CreatedDate = c.CreatedDate,
                                ModifiedDate = c.ModifiedDate,
                                ClientName = c.Client?.ClientName ?? "",
                                CreatedByName = c.CreatedByUser?.Username ?? ""
                            })
                            .ToList();

            return Json(result);
        }

        [Authorize(Policy = Permissions.ChainOfCustody.View)]
        public async Task<IActionResult> Upsert(int? id)
        {
            var products = await _productService.GetAll();
            var productsTypes = await _productTypeService.GetAll();
            var testPropertyCategories = await _testPropertyCategory.GetAll();
            var unitOfMeasures = await _unitOfMeasureService.GetAll(p => p.UnitOfMeasureType == "Quantity");

            if(unitOfMeasures != null)
            {
                _model.UnitOfMeasureList = unitOfMeasures.OrderBy(u => u.UnitOfMeasureName).Select(u => new SelectListItem
                {
                    Value = u.UnitOfMeasureId.ToString(),
                    Text = u.UnitOfMeasureName
                });
            }

            if (products != null)
            {
                _model.ProductList = products.OrderBy(p => p.ProductName).Select(p => new SelectListItem
                {
                    Value = p.ProductId.ToString(),
                    Text = p.ProductName
                });
            }

            if (productsTypes != null)
            {
                _model.ProductTypeList = productsTypes.OrderBy(p => p.ProductTypeName).Select(p => new SelectListItem
                {
                    Value = p.ProductTypeId.ToString(),
                    Text = p.ProductTypeName
                }
                );
            }
            if (testPropertyCategories != null)
            {
                _model.TestPropertyCategoryList = testPropertyCategories.OrderBy(t => t.TestPropertyCategoryName).Select(t => new SelectListItem
                {
                    Value = t.TestPropertyCategoryId.ToString(),
                    Text = t.TestPropertyCategoryName
                });
            }

            if (id == null || id == 0)
            {

                var userId = int.Parse(User.GetUserId() ?? "0");
                if (userId == 0)
                    return BadRequest("User ID is missing.");

                var user = await _userService.GetUser(userId);
                if(user == null)
                     return BadRequest("User not found.");

                var clientId = User.GetClientId();
                if (!clientId.HasValue)
                    return BadRequest("Client ID is missing.");

                var client = await _clientService.Get(c => c.ClientId == clientId.Value);
                if (client == null)
                    return BadRequest("Client not found.");

                var labLocationId = User.GetLabLocationId();
                if (!labLocationId.HasValue)
                    return BadRequest("Lab Location ID is missing");

                var labLocation = await _labLocationService.Get(l => l.LabLocationId == labLocationId.Value);
                if (labLocation == null)
                    return BadRequest("Lab Location not found.");

                _model.ChainOfCustody = new ChainOfCustodyDto
                {
                    COCNumber = await _chainOfCustodyService.GenerateCOCNumber(labLocation.Code, client.ClientCode),
                    ClientId = clientId.Value,
                    Client = client,
                    CreatedBy = userId,
                    CreatedByUser = user,
                    Samples = new List<SampleDto>() { 
                        new SampleDto() { 
                            Quantity = 1,
                            SampledDate = DateTime.Now
                        } 
                    }
                };

                return View(_model);
            }

            _model.ChainOfCustody = await _chainOfCustodyService.Get((int)id);

            if (_model.ChainOfCustody == null)
                return NotFound();

            return View(_model);
        }

        [Authorize(Policy = Permissions.ChainOfCustody.Add)]
        [Authorize(Policy = Permissions.ChainOfCustody.Edit)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Save(ChainOfCustodyVM vm)
        {
            if (!ModelState.IsValid)
                return ValidationErrorResponse();

            var dto = vm.ChainOfCustody;

            bool isEdit = dto.COCId > 0;

            dto = isEdit
                ? await _chainOfCustodyService.Update(dto)
                : await _chainOfCustodyService.Save(dto);

            // Uncomment if client want qrcode generator
            //var pdfUrl = await GenerateAndSavePdfAsync(dto);

            return Json(new
            {
                success = true,
                message = isEdit ? "Chain of Custody updated successfully." : "Chain of Custody added successfully.",
                isEdit,
                cocId = dto.COCId,
                //pdfUrl
            });
        }

        [Authorize(Policy = Permissions.ChainOfCustody.Add)]
        [Authorize(Policy = Permissions.ChainOfCustody.Edit)]
        [HttpPost]
        public async Task<IActionResult> SendEmailCOC(int cocId, bool isEdit)
        {
            try
            {
                var dto = await _chainOfCustodyService.Get(cocId);
                if (dto == null)
                {
                    return Json(new
                    {
                        success = false,
                        message = "Chain of Custody not found."
                    });
                }

                ResultResponse result;

                if (isEdit)
                {
                    result = await _chainOfCustodyService.SendEmailCOCUpdated(dto);
                }
                else
                {
                    result = await _chainOfCustodyService.SendEmailCOCCreated(dto);
                }

                if (result.IsSuccess)
                {
                    return Json(new
                    {
                        success = true,
                        message = result.Message
                    });
                }
                else
                {
                    return Json(new
                    {
                        success = false,
                        message = result.Message
                    });
                }
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = $"An unexpected error occurred while sending the email: {ex.Message}"
                });
            }
        }

        [Authorize(Policy = Permissions.ChainOfCustody.Delete)]
        [HttpDelete]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _chainOfCustodyService.Delete(id);

            if (!deleted)
            {
                return Json(new
                {
                    success = false,
                    message = "Chain of Custody not found."
                });
            }

            return Json(new
            {
                success = true,
                message = "Chain of Custody deleted successfully."
            });
        }

        [Authorize(Policy = Permissions.ChainOfCustody.Add)]
        [Authorize(Policy = Permissions.ChainOfCustody.Edit)]
        public async Task<IActionResult> GenerateNextCOCNumber()
        {
            var clientId = User.GetClientId();
            if (!clientId.HasValue)
                return BadRequest("Client ID is missing.");

            var client = await _clientService.Get(c => c.ClientId == clientId.Value);
            if (client == null)
                return BadRequest("Client not found.");

            var labLocationId = User.GetLabLocationId();
            if (!labLocationId.HasValue)
                return BadRequest("Lab Location ID is missing");

            var labLocation = await _labLocationService.Get(l => l.LabLocationId == labLocationId.Value);
            if (labLocation == null)
                return BadRequest("Lab Location not found.");

            var NextCOCNumber =  await _chainOfCustodyService.GenerateCOCNumber(labLocation.Code, client.ClientCode);
            return Ok(NextCOCNumber);
        }

        public async Task<IActionResult> GetProductsByProductType (int productTypeId)
        {
            var products = await _productService.GetAll(p => p.ProductTypeId == productTypeId) ?? new List<ProductDto>();

            var result = products?.OrderBy(p => p.ProductName).Select(p => new SelectListItem
            {
                Value = p.ProductId.ToString(),
                Text = p.ProductName
            });

            return Json( new { products = result, success = true } );
        }

        private async Task<string> GenerateAndSavePdfAsync(ChainOfCustodyDto dto)
        {
            var pdfModel = ChainOfCustodyPdfFactory.Create(dto);
            var pdfBytes = QRCodeHelper.Generate(pdfModel);

            // File naming
            var timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
            var fileName = $"COC_{timestamp}.pdf";
            var pdfDir = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "pdfs");

            // Ensure directory exists
            Directory.CreateDirectory(pdfDir);

            // Save file
            var filePath = Path.Combine(pdfDir, fileName);
            await System.IO.File.WriteAllBytesAsync(filePath, pdfBytes);

            // Return relative URL
            return $"/pdfs/{fileName}";
        }
    }
}
