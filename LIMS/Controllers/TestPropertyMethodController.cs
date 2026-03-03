using Applications.DTOs;
using Applications.Interfaces;
using Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LIMS.Controllers
{
    public class TestPropertyMethodController : BaseController
    {
        private readonly ITestPropertyMethodService _testPropertyMethodService;
        public TestPropertyMethodController(ITestPropertyMethodService testPropertyMethodService)
        {
            _testPropertyMethodService = testPropertyMethodService;
        }

        [Authorize(Policy = Permissions.TestProperty.View)]
        public IActionResult Index()
        {
            return View();
        }

        [Authorize(Policy = Permissions.TestProperty.View)]
        [HttpGet]
        public async Task<IActionResult> GetTestPropertyMethods()
        {
            var TestPropertyMethods = await _testPropertyMethodService.GetAll() ?? new List<TestPropertyMethodDto>();
            return Json(TestPropertyMethods?.OrderBy(c => c.TestPropertyMethodName));
        }

        [Authorize(Policy = Permissions.TestProperty.View)]
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var testPropertyMethod = await _testPropertyMethodService.Get(c => c.TestPropertyMethodId == id);
            if (testPropertyMethod == null)
            {
                return NotFound(new { message = "Test Property Method not found." });
            }
            return Json(testPropertyMethod);
        }

        [Authorize(Policy = Permissions.TestProperty.Add)]
        [Authorize(Policy = Permissions.TestProperty.Edit)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Save(TestPropertyMethodDto dto)
        {
            if (!ModelState.IsValid)
                return ValidationErrorResponse();

            bool isEdit = dto.TestPropertyMethodId > 0;

            try
            {
                var savedTestPropertyMethod = isEdit
               ? await _testPropertyMethodService.Update(dto)
               : await _testPropertyMethodService.Save(dto);

                return Json(new
                {
                    success = true,
                    message = isEdit ? "Test Property Method updated successfully." : "Test Property Method added successfully.",
                    isEdit,
                    data = savedTestPropertyMethod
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
                    message = "An unexpected error occurred while saving the test property method."
                });
            }
        }

        [Authorize(Policy = Permissions.TestProperty.Delete)]
        [HttpDelete]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _testPropertyMethodService.Delete(id);

            if (!deleted)
            {
                return Json(new
                {
                    success = false,
                    message = "Test Property Method not found."
                });
            }

            return Json(new
            {
                success = true,
                message = "Test Property Method deleted successfully."
            });
        }
    }
}
