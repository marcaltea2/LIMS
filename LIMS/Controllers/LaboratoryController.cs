using Applications.DTOs;
using Applications.Interfaces;
using Applications.Services;
using Common.Helpers.Models;
using Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LIMS.Controllers
{
    [Authorize(Roles = RoleNames.Admin)]
    public class LaboratoryController : BaseController
    {
        private readonly ILabLocationService _labLocationService;

        public LaboratoryController(ILabLocationService labLocationService)
        {
            _labLocationService = labLocationService;
        }

        [Authorize(Policy = Permissions.Laboratory.View)]
        public IActionResult Index()
        {
            return View();
        }

        [Authorize(Policy = Permissions.Laboratory.View)]
        [HttpGet]
        public async Task<IActionResult> GetLabLocations()
        {
            var labLocations = await _labLocationService.GetAll() ?? Enumerable.Empty<LabLocationDto>();
            return Json(labLocations?.OrderBy(c => c.Name));
        }

        [Authorize(Policy = Permissions.Laboratory.View)]
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var labLocation = await _labLocationService.Get(c => c.LabLocationId == id);
            if (labLocation == null)
            {
                return NotFound(new { message = "Lab Location not found." });
            }
            return Json(labLocation);
        }

        [Authorize(Policy = Permissions.Laboratory.Add)]
        [Authorize(Policy = Permissions.Laboratory.Edit)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Save(LabLocationDto dto)
        {
            if (!ModelState.IsValid)
                return ValidationErrorResponse();

            bool isEdit = dto.LabLocationId > 0;

            try
            {
                var savedLabLocation = isEdit
               ? await _labLocationService.Update(dto)
               : await _labLocationService.Save(dto);

                return Json(new
                {
                    success = true,
                    message = isEdit ? "Lab Location updated successfully." : "Lab Location added successfully.",
                    isEdit,
                    data = savedLabLocation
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
                    message = "An unexpected error occurred while saving the lab location."
                });
            }
        }

        [Authorize(Policy = Permissions.Laboratory.Delete)]
        [HttpDelete]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _labLocationService.Delete(id);

            if (!deleted)
            {
                return Json(new
                {
                    success = false,
                    message = "Lab Location not found."
                });
            }

            return Json(new
            {
                success = true,
                message = "Lab Location deleted successfully."
            });
        }
    }
}
