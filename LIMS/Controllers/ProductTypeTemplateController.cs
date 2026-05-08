using Applications.DTOs;
using Applications.Interfaces;
using Common.Helpers.Models;
using Domain.Constants;
using LIMS.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace LIMS.Controllers
{
    [Authorize(Roles = RoleNames.Admin)]
    public class ProductTypeTemplateController : Controller
    {
        private readonly ITestPropertyService _testPropertyService;
        private readonly IProductTypeTemplateService _productTypeTemplateService;
        private readonly IProductTypeService _productTypeService;
        private readonly ITestPropertyCategoryService _testPropertyCategoryService;

        public ProductTypeTemplateController(ITestPropertyService testPropertyService, IProductTypeTemplateService productTypeTemplateService, IProductTypeService productTypeService, ITestPropertyCategoryService testPropertyCategoryService)
        {
            _testPropertyService = testPropertyService;
            _productTypeTemplateService = productTypeTemplateService;
            _productTypeService = productTypeService;
            _testPropertyCategoryService = testPropertyCategoryService;
        }

        [Authorize(Policy = Permissions.ProductTypeTemplate.View)]
        public async Task<IActionResult> Index()
        {
            return View();
        }

        public async Task<IActionResult> GetSavedTemplates()
        {
            var templates = await _productTypeTemplateService.GetAll(includeProperties: "ProductType");

            var result = templates?
                .GroupBy(t => t.ProductType?.ProductTypeId)
                .Select(g => g.First())
                .Select(t => new
                {
                    productTypeId = t.ProductType?.ProductTypeId,
                    productTypeName = t.ProductType?.ProductTypeName ?? string.Empty,
                    createdDate = t.CreatedDate,
                    modifiedDate = t.ModifiedDate
                }) ?? Enumerable.Empty<object>();

            return Json(result);
        }

        [Authorize(Policy = Permissions.ProductTypeTemplate.View)]
        public async Task<IActionResult> Upsert(int? productTypeId)
        {
            var productTypes = await _productTypeService.GetAll() ?? Enumerable.Empty<ProductTypeDto>();
            var testCategories = await _testPropertyCategoryService.GetAll() ?? Enumerable.Empty<TestPropertyCategoryDto>();
            var testProperties = await _testPropertyService.GetAll() ?? Enumerable.Empty<TestPropertyDto>();
            ViewBag.ReturnUrl = Request.Headers["Referer"].ToString();

            ProductTypeTemplateDto? template = null;

            if (productTypeId.HasValue && productTypeId.Value != 0)
            {
                template = (await _productTypeTemplateService.GetAll(t => t.ProductTypeId == productTypeId, includeProperties: "TestPropertyCategory"))
                    ?.OrderBy(t => t.RowNumber)
                    .FirstOrDefault();
            }

            var viewModel = new ProductTypeTemplateVM
            {
                ProductTypeId = productTypeId ?? 0,
                TestPropertyCategoryId = template?.TestPropertyCategoryId ?? 0,

                ProductTypes = productTypes
                    .OrderBy(t => t.ProductTypeName)
                    .Select(pt => new SelectListItem
                    {
                        Value = pt.ProductTypeId.ToString(),
                        Text = pt.ProductTypeName
                    }),

                Categories = testCategories
                    .OrderBy(c => c.TestPropertyCategoryName)
                    .Select(c => new SelectListItem
                    {
                        Value = c.TestPropertyCategoryId.ToString(),
                        Text = c.TestPropertyCategoryName
                    }),

                Properties = testProperties
                    .OrderBy(c => c.TestPropertyName)
                    .Select(c => new SelectListItem
                    {
                        Value = c.TestPropertyId.ToString(),
                        Text = c.TestPropertyName
                    }),
            };

            return View(viewModel);
        }

        [Authorize(Policy = Permissions.ProductTypeTemplate.View)]
        public async Task<IActionResult> GetTemplates(int productTypeId)
        {
            var templates = await _productTypeTemplateService.GetAll(t => t.ProductTypeId == productTypeId, includeProperties: "ProductType,TestProperty,TestPropertyCategory,TestProperty.TestPropertyMethod");

            var result = templates?
                .OrderBy(t => t.RowNumber)
                .Select(t => new
                {
                    testPropertyId = t.TestPropertyId,
                    testpropertyCategoryId = t.TestPropertyCategoryId,
                    rowNumber = t.RowNumber,
                    testPropertyName = t.TestProperty?.TestPropertyName ?? string.Empty,
                    testMethod = t.TestProperty?.TestPropertyMethod?.TestPropertyMethodName ?? string.Empty
                }) ?? Enumerable.Empty<object>();

            return Json(result);
        }

        [Authorize(Policy = Permissions.ProductTypeTemplate.Add)]
        [HttpPost]
        public async Task<IActionResult> SaveTemplates([FromBody] SaveTemplatesRequest request)
        {
            if (request == null || request.Templates == null)
                return Json(new { success = false, message = "Invalid data." });

            await _productTypeTemplateService.SaveTemplates(request.ProductTypeId, request.TestPropertyCategoryId, request.Templates);
            return Json(new { success = true });
        }

        [Authorize(Policy = Permissions.ProductTypeTemplate.Add)]
        [HttpDelete]
        public async Task<IActionResult> DeleteTemplate(int id)
        {
            var deleted = await _productTypeTemplateService.DeleteTemplate(id);

            if (!deleted)
            {
                return Json(new { success = false, message = "Template not found." });
            }

            return Json(new { success = true, message = "Template deleted successfully." });

        }
    }
}
