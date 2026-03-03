using Applications.DTOs;
using Applications.Interfaces;
using Domain.Constants;
using Domain.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LIMS.Controllers
{
    public class TestPropertyCategoryController : BaseController
    {
        private readonly ITestPropertyCategoryService _testPropertyCategoryService;
        public TestPropertyCategoryController(ITestPropertyCategoryService testPropertyCategoryService)
        {
            _testPropertyCategoryService = testPropertyCategoryService;
        }

        [Authorize(Policy = Permissions.TestProperty.View)]
        public IActionResult Index()
        {
            return View();
        }

        [Authorize(Policy = Permissions.TestProperty.View)]
        [HttpGet]
        public async Task<IActionResult> GetTestPropertyCategories()
        {
            var testPropertyCategories = await _testPropertyCategoryService.GetAll() ?? new List<TestPropertyCategoryDto>();
            return Json(testPropertyCategories?.OrderBy(c => c.TestPropertyCategoryName));
        }

        [Authorize(Policy = Permissions.TestProperty.View)]
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var testPropertyCategory = await _testPropertyCategoryService.Get(c => c.TestPropertyCategoryId == id);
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
