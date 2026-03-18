using Applications.DTOs;
using Applications.Interfaces;
using Applications.Services;
using Domain.Constants;
using Domain.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LIMS.Controllers
{
    public class TestPropertyCategoryController : BaseController
    {
        private readonly ITestPropertyCategoryService _testPropertyCategoryService;
        private readonly IProductTypeService _productTypeService;
        public TestPropertyCategoryController(ITestPropertyCategoryService testPropertyCategoryService, IProductTypeService productTypeService)
        {
            _testPropertyCategoryService = testPropertyCategoryService;
            _productTypeService = productTypeService;
        }

        [Authorize(Policy = Permissions.TestProperty.View)]
        public async Task<IActionResult> Index()
        {
            var productTypes = await _productTypeService.GetAll();
            ViewBag.ProductTypes = productTypes?.OrderBy(t => t.ProductTypeName).ToList() ?? new List<ProductTypeDto>();
            return View();
        }

        [Authorize(Policy = Permissions.TestProperty.View)]
        [HttpGet]
        public async Task<IActionResult> GetTestPropertyCategories()
        {
            var testPropertyCategories = await _testPropertyCategoryService.GetAll(includeProperties:"ProductType") ?? new List<TestPropertyCategoryDto>();
            var result = testPropertyCategories.OrderBy(t => t.TestPropertyCategoryName);
            return Json(new {succecss = true, data = result});
        }

        [Authorize(Policy = Permissions.TestProperty.View)]
        [HttpGet]
        public async Task<IActionResult> GetTestPropertyCategoryByProductTypeId(int? productTypeId)
        {
            var testPropertyCategories = await _testPropertyCategoryService.GetAll(t => t.ProductTypeId == productTypeId, includeProperties: "ProductType") ?? new List<TestPropertyCategoryDto>();
            var result = testPropertyCategories.OrderBy(t => t.TestPropertyCategoryName);
            return Json(new { success = true, data = result });
        }

        [Authorize(Policy = Permissions.TestProperty.View)]
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var testPropertyCategory = await _testPropertyCategoryService.Get(c => c.TestPropertyCategoryId == id, includeProperties:"ProductType");
            if (testPropertyCategory == null)
            {
                return NotFound(new { message = "Test Property Category not found." });
            }
            return Json(testPropertyCategory);
        }

        [Authorize(Policy = Permissions.TestProperty.Add)]
        [Authorize(Policy = Permissions.TestProperty.Edit)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Save(TestPropertyCategoryDto dto)
        {
            if (!ModelState.IsValid)
                return ValidationErrorResponse();

            bool isEdit = dto.TestPropertyCategoryId > 0;

            try
            {
                var savedTestPropertyCategory = isEdit
               ? await _testPropertyCategoryService.Update(dto)
               : await _testPropertyCategoryService.Save(dto);

                return Json(new
                {
                    success = true,
                    message = isEdit ? "Test Property Category updated successfully." : "Test Property Category added successfully.",
                    isEdit,
                    data = savedTestPropertyCategory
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
                    message = "An unexpected error occurred while saving the test property category."
                });
            }
        }

        [Authorize(Policy = Permissions.TestProperty.Delete)]
        [HttpDelete]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _testPropertyCategoryService.Delete(id);

            if (!deleted)
            {
                return Json(new
                {
                    success = false,
                    message = "Test Property Category not found."
                });
            }

            return Json(new
            {
                success = true,
                message = "Test Property Category deleted successfully."
            });
        }
    }
}
