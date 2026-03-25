using Applications.DTOs;
using Applications.Interfaces;
using Applications.Services;
using Common.Helpers.Models;
using Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LIMS.Controllers
{
    [Authorize(Roles = $"{RoleNames.Admin},{RoleNames.Tester},{RoleNames.Certifier},{RoleNames.Approver}, {RoleNames.OIC}")]
    public class CalibrationController : BaseController
    {
        private readonly ICalibrationService _calibrationService;

        public CalibrationController(ICalibrationService calibrationService)
        {
            _calibrationService = calibrationService;
        }

        [Authorize(Policy = Permissions.Calibration.View)]
        public IActionResult Index(int? equipmentId, string equipmentName)
        {
            ViewBag.EquipmentId = equipmentId;
            ViewBag.EquipmentName = equipmentName;

            var calibration = new CalibrationDto
            {
                CalibrationDate = DateTime.Now,
                NextCalibrationDate = DateTime.Now.AddMonths(6),
                EquipmentId = equipmentId ?? 0,
            };
            return View(calibration);
        }

        [Authorize(Policy = Permissions.Calibration.View)]
        public async Task<IActionResult> GetCalibrations(int equipmentId)
        {
            var calibrations = await _calibrationService.GetAll(c => c.EquipmentId == equipmentId, includeProperties:"Equipment");
            return Json(calibrations?.OrderByDescending(c => c.CalibrationDate).ToList() ?? new List<CalibrationDto>());
        }

        [Authorize(Policy = Permissions.Calibration.View)]
        public async Task<IActionResult> Edit(int id)
        {
            var calibration = await _calibrationService.Get(c => c.CalibrationId == id, includeProperties: "Equipment");
            if (calibration == null)
            {
                return NotFound(new { message = "Calibration not found." });
            }
            return Json(calibration);
        }

        [Authorize(Policy = Permissions.Calibration.Add)]
        [Authorize(Policy = Permissions.Calibration.Edit)]
        [HttpPost]
        public async Task<IActionResult> Save(CalibrationDto dto)
        {
            if (!ModelState.IsValid)
                return ValidationErrorResponse();

            bool isEdit = dto.CalibrationId > 0;

            try
            {
                var savedCalibration = isEdit
                ? await _calibrationService.Update(dto)
                : await _calibrationService.Save(dto);

                return Json(new
                {
                    success = true,
                    message = isEdit ? "Calibration updated successfully." : "Calibration added successfully.",
                    isEdit,
                    data = savedCalibration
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
                    message = "An unexpected error occurred while saving the calibration."
                });
            }
        }

        [Authorize(Policy = Permissions.Calibration.Delete)]
        [HttpDelete]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _calibrationService.Delete(id);

            if (!deleted)
            {
                return Json(new
                {
                    success = false,
                    message = "Calibration not found."
                });
            }

            return Json(new
            {
                success = true,
                message = "Calibration deleted successfully."
            });
        }
    }
}
