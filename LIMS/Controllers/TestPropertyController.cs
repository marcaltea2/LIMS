using Applications.DTOs;
using Applications.Interfaces;
using Applications.Services;
using Common.Helpers.Models;
using Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace LIMS.Controllers
{
    [Authorize(Roles = $"{RoleNames.Admin},{RoleNames.Tester},{RoleNames.Certifier},{RoleNames.Approver}")]
    public class TestPropertyController : BaseController
    {
        private readonly ITestPropertyService _testPropertyService;
        private readonly ITestPropertyCategoryService _testPropertyCategoryService;
        private readonly ITestPropertyMethodService _testPropertyMethodService;
        public TestPropertyController(ITestPropertyService testPropertyService, ITestPropertyCategoryService testPropertyCategoryService, ITestPropertyMethodService testPropertyMethodService)
        {
            _testPropertyService = testPropertyService;
            _testPropertyCategoryService = testPropertyCategoryService;
            _testPropertyMethodService = testPropertyMethodService;
        }

        [Authorize(Policy = Permissions.TestProperty.View)]
        public async Task<IActionResult> Index()
        {

            var testCategories = await _testPropertyCategoryService.GetAll();
            var testMethods = await _testPropertyMethodService.GetAll();

            ViewBag.TestCategories = testCategories?.OrderBy(t => t.TestPropertyCategoryId).ToList() ?? new List<TestPropertyCategoryDto>();
            ViewBag.TestMethods = testMethods?.OrderBy(t => t.TestPropertyMethodName).ToList() ?? new List<TestPropertyMethodDto>();

            return View();
        }

        [Authorize(Policy = Permissions.TestProperty.View)]
        [HttpGet]
        public async Task<IActionResult> GetTestProperties()
        {
            var testProperties = await _testPropertyService.GetAll(includeProperties: "TestPropertyCategory,TestPropertyMethod") ?? new List<TestPropertyDto>();
            var result = testProperties?.OrderBy(c => c.TestPropertyName);
            return Json( new { success = true, data = result } );
        }

        [Authorize(Policy = Permissions.TestProperty.View)]
        [HttpGet]
        public async Task<IActionResult> GetTestPropertiesByTestCategoryId(int? testCategoryId)
        {
            var testProperties = await _testPropertyService.GetAll(t => t.TestPropertyCategoryId == testCategoryId, includeProperties: "TestPropertyCategory,TestPropertyMethod") ?? new List<TestPropertyDto>();
            var result = testProperties.OrderBy(p => p.TestPropertyName).Select(p => new SelectListItem
            {
                Value = p.TestPropertyId.ToString(),
                Text = $"{p.TestPropertyName} | {p.TestPropertyMethod?.TestPropertyMethodName}"
            });
            return Json(new { success = true, data = result });
        }

        [Authorize(Policy = Permissions.TestProperty.View)]
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var testProperty = await _testPropertyService.Get(c => c.TestPropertyId == id);
            if (testProperty == null)
            {
                return NotFound(new { message = "Test Property not found." });
            }
            return Json(testProperty);
        }

        [Authorize(Policy = Permissions.TestProperty.Add)]
        [Authorize(Policy = Permissions.TestProperty.Edit)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Save(TestPropertyDto dto)
        {
            if (!ModelState.IsValid)
                return ValidationErrorResponse();

            bool isEdit = dto.TestPropertyId > 0;

            try
            {
                var savedTestProperty = isEdit
               ? await _testPropertyService.Update(dto)
               : await _testPropertyService.Save(dto);

                return Json(new
                {
                    success = true,
                    message = isEdit ? "Test Property updated successfully." : "Test Property added successfully.",
                    isEdit,
                    data = savedTestProperty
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
                    message = "An unexpected error occurred while saving the test property."
                });
            }
        }

        [Authorize(Policy = Permissions.TestProperty.Delete)]
        [HttpDelete]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _testPropertyService.Delete(id);

            if (!deleted)
            {
                return Json(new
                {
                    success = false,
                    message = "Test Property not found."
                });
            }

            return Json(new
            {
                success = true,
                message = "Test Property deleted successfully."
            });
        }
    }
}
