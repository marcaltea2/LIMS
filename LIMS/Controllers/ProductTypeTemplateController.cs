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
            //var properties = await _testPropertyService.GetAll(includeProperties: "TestPropertyMethod") ?? Enumerable.Empty<TestPropertyDto>();
            var productTypes = await _productTypeService.GetAll() ?? Enumerable.Empty<ProductTypeDto>();
            //var categories = await _testPropertyCategoryService.GetAll() ?? Enumerable.Empty<TestPropertyCategoryDto>();

            var viewModel = new ProductTypeTemplateVM
            {
                //Properties = properties.OrderBy(p => p.TestPropertyName).Select(p => new SelectListItem
                //{
                //    Value = p.TestPropertyId.ToString(),
                //    Text = $"{p.TestPropertyName} | {p.TestPropertyMethod?.TestPropertyMethodName}"
                //}),

                ProductTypes = productTypes.OrderBy(t => t.ProductTypeName).Select(pt => new SelectListItem
                {
                    Value = pt.ProductTypeId.ToString(),
                    Text = pt.ProductTypeName
                }),

                //Categories = categories.OrderBy(t => t.TestPropertyCategoryName).Select(pt => new SelectListItem
                //{
                //    Value = pt.TestPropertyCategoryId.ToString(),
                //    Text = pt.TestPropertyCategoryName
                //})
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
    }
}
