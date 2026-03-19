using Applications.DTOs;
using Applications.Interfaces;
using Applications.Services;
using Common.Helpers;
using Common.Helpers.Models;
using Domain.Constants;
using LIMS.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Linq.Expressions;

namespace LIMS.Controllers
{
    [Authorize]

    public class SamplesController : BaseController
    {
        private readonly ISampleService _sampleService;
        private readonly IProductService _productService;
        private readonly IProductTypeService _productTypeService;
        private readonly ITestPropertyCategoryService _requiredTestService;
        private readonly IUnitOfMeasureService _unitOfMeasureService;

        public SamplesController(ISampleService sampleService, 
                                 IProductService productService,
                                 ITestPropertyCategoryService requiredTestService, 
                                 IUnitOfMeasureService unitOfMeasureService,
                                 IProductTypeService productTypeService)
        {
            _sampleService = sampleService;
            _productService = productService;
            _requiredTestService = requiredTestService;
            _unitOfMeasureService = unitOfMeasureService;
            _productTypeService = productTypeService;
        }

        [Authorize(Policy = Permissions.Sample.View)]
        public IActionResult Index(string category, string title)
        {
            return LoadSampleView(category, title, "Index");
        }

        [Authorize(Policy = Permissions.Sample.View)]
        public async Task<IActionResult> GetSamples(string category, string? role)
        {
            return await LoadSamples(category, role);
        }

        [Authorize(Policy = Permissions.Sample.View)]
        public IActionResult ForTesting(string category, string title)
        {
            return LoadSampleView(category, title, "ForTesting");
        }

        [Authorize(Policy = Permissions.Sample.View)]
        public async Task<IActionResult> GetForTesting(string category, string? role)
        {
            return await LoadSamples(category, role);
        }

        [Authorize(Policy = Permissions.Sample.View)]
        public async Task<IActionResult> Get(Guid id)
        {
            var sample = await _sampleService.Get(id);

            if (sample == null) return NotFound();

            sample.DateReceived ??= DateTime.Now;
            sample.DateReturned ??= DateTime.Now;

            return Json(sample);
        }

        [Authorize(Policy = Permissions.Sample.View)]
        public async Task<IActionResult> GetClientSample(Guid id)
        {
            var sample = await _sampleService.Get(id);

            if (sample == null) return NotFound();

            sample.DateReceived ??= DateTime.Now;
            sample.DateReturned ??= DateTime.Now;

            var products = await _productService.GetAll(p => p.ProductTypeId ==  sample.Product.ProductTypeId);
            var productList = products?
                .OrderBy(p => p.ProductName)
                .Select(p => new
                {
                    p.ProductId,
                    p.ProductName
                });

            var testPropertyCategories = await _requiredTestService.GetAll();
            var testPropertyList = testPropertyCategories?
                .OrderBy(rt => rt.TestPropertyCategoryName)
                .Select(rt => new
                {
                    rt.TestPropertyCategoryId,
                    rt.TestPropertyCategoryName
                });

            var unitOfMeasures = await _unitOfMeasureService.GetAll();
            var unitOfMeasureList = unitOfMeasures ?
                .OrderBy(u => u.UnitOfMeasureName)
                .Select(u => new
                {
                    u.UnitOfMeasureId,
                    u.UnitOfMeasureName
                });

            var productTypes = await _productTypeService.GetAll();
            var productTypeList = productTypes?
                .OrderBy(p => p.ProductTypeName)
                .Select(p => new
                {
                    p.ProductTypeId,
                    p.ProductTypeName
                });

            return Json(new
            {
                success = true,
                data = sample,
                products = productList,
                testPropertyCategories = testPropertyList,
                unitOfMeasures = unitOfMeasureList,
                productTypes = productTypeList
            });
        }

        [Authorize(Policy = Permissions.Sample.Edit)]
        [HttpPost]
        public async Task<IActionResult> UpdateStatus(SampleDto sample)
        {
            try
            {
                sample.DateReceived = sample.IsReceived ? sample.DateReceived : null;
                sample.DateReturned = sample.IsReturned ? sample.DateReturned : null;

                var updatedSample = await _sampleService.UpdateStatus(sample);

                if(!sample.IsReceived && !sample.IsReturned)
                {
                    return Json(new
                    {
                        success = false,
                        message = "Either Received or Returned must be checked.",
                    });
                }

                return Json(new
                {
                    success = true,
                    message = "Sample submitted has been updated.",
                    data = updatedSample
                });
            }
            catch (InvalidOperationException ex)
            {
                return Json(new
                {
                    success = false,
                    message = ex.Message
                });
            }
            catch (Exception)
            {
                return Json(new
                {
                    success = false,
                    message = "An unexpected error occurred while updating the sample."
                });
            }
        }

        [Authorize(Policy = Permissions.Sample.Edit)]
        [HttpPost]
        public async Task<IActionResult> ResubmitSample([FromBody] SampleDto sample)
        {
            if (!ModelState.IsValid)
                return ValidationErrorResponse();

            try
            {
                var updatedSample = await _sampleService.ResubmitSample(sample);

                var sampleList = new SamplesList
                {
                    SampleId = updatedSample!.SampleId,
                    LabTestId = 0,
                    COCId = updatedSample.COCId,
                    COCNumber = updatedSample.ChainOfCustody.COCNumber,
                    ClientName = updatedSample.ChainOfCustody.Client.ClientName,
                    ProductName = updatedSample.Product.ProductName,
                    SampleSource = updatedSample.SampleSource,
                    SampledDate = updatedSample.SampledDate,
                    Quantity = updatedSample.Quantity,
                    RequestedBy = updatedSample.ChainOfCustody.CreatedByUser.FullName,
                    TestedBy = string.Empty,
                    StatusId = updatedSample.StatusId,
                    Status = updatedSample.SampleStatus.StatusName,
                    LabTestNumber = string.Empty,
                    RequestStatus = "Pending Request",
                    Remarks = updatedSample.Remarks ?? "",
                    CreatedDate = updatedSample.ChainOfCustody.CreatedDate,
                    ModifiedDate = updatedSample.ChainOfCustody.ModifiedDate,
                    IsReceived = updatedSample.IsReceived,
                    DateReceived = updatedSample.DateReceived,
                    IsReturned = updatedSample.IsReturned,
                    DateReturned = updatedSample.DateReturned
                };
                return Json(new
                {
                    success = true,
                    message = "Sample has been re-submitted.",
                    data = updatedSample,
                    sampleList = sampleList
                });
            }
            catch (Exception)
            {
                return Json(new
                {
                    success = false,
                    message = "An unexpected error occurred while updating the sample."
                });
            }
        }

        [HttpPost]
        public async Task<IActionResult> SendEmailSamples([FromBody]SampleDto sample)
        {
            if (sample == null)
            {
                return Json(new
                {
                    success = false,
                    message = "Invalid sample data provided."
                });
            }

            try
            {
                ResultResponse result;

                if (sample.IsReceived)
                {
                    result = await _sampleService.SendEmailSampleReceived(sample);
                }
                else if(sample.IsReturned)
                {
                    result = await _sampleService.SendEmailSampleReturn(sample);
                }
                else
                {
                    result = new ResultResponse(true, "Sample status updated successfully.");
                }

                return Json(new
                {
                    success = result.IsSuccess,
                    message = result.Message,
                    data = sample
                });

                //return Json(new
                //{
                //    success = true,
                //    message = sample.IsReceived
                //                ? "Sample received and email sent to client successfully."
                //                : sample.IsReturned
                //                    ? "Sample returned and email sent to client successfully."
                //                    : "Sample updated successfully.",
                //    data = sample
                //});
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
        public async Task<IActionResult> SendEmailSamplesResubmit([FromBody] SampleDto sample)
        {
            if (sample == null)
            {
                return Json(new
                {
                    success = false,
                    message = "Invalid sample data provided."
                });
            }

            try
            {
                ResultResponse result;

                result = await _sampleService.SendEmailSampleResubmitted(sample);

                return Json(new
                {
                    success = result.IsSuccess,
                    message = result.Message,
                    data = sample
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

        private IActionResult LoadSampleView(string category, string title, string viewName)
        {
            var role = User.GetUserRole();

            ViewData["Title"] = title;
            ViewBag.Category = category;
            ViewBag.UserRole = role;

            return View(viewName);
        }

        private async Task<IActionResult> LoadSamples(string category, string? role)
        {
            var userId = int.TryParse(User.GetUserId(), out var id) ? id : 0;
            var clientId = User.GetClientId();

            var samples = await _sampleService.GetSamples(category, role!, clientId, userId);

            switch (category)
            {
                case "RequestForTesting":
                    samples = samples
                            .OrderByDescending(s => s.DateReturned.HasValue)
                            .ThenByDescending(s => s.DateReturned) 
                            .ThenByDescending(s => s.DateReceived.HasValue && !s.DateReturned.HasValue)
                            .ThenByDescending(s => s.DateReceived)
                            .ThenByDescending(s => s.ModifiedDate ?? s.CreatedDate);
                    break;
                default:
                    samples = samples.OrderByDescending(s => s.ModifiedDate ?? s.CreatedDate);
                    break;
            }
            return Json(samples);
        }
    }
}
