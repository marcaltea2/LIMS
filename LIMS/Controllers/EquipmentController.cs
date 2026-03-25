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
    public class EquipmentController : BaseController
    {
        private readonly IEquipmentService _equipmentService;
        private readonly IEquipmentStatusService _equipmentStatusService;
        private readonly ILabLocationService _labLocationService;

        public EquipmentController(IEquipmentService equipmentService, IEquipmentStatusService equipmentStatusService, ILabLocationService labLocationService)
        {
            _equipmentService = equipmentService;
            _equipmentStatusService = equipmentStatusService;
            _labLocationService = labLocationService;
        }

        [Authorize(Policy = Permissions.Equipment.View)]
        public async Task<IActionResult> Index()
        {
            var statuses = await _equipmentStatusService.GetAll();
            var labLocations = await _labLocationService.GetAll();
            ViewBag.LabLocations = labLocations?.OrderBy(l => l.Name).ToList() ?? new List<LabLocationDto>();
            ViewBag.Statuses = statuses?.OrderBy(s => s.StatusName).ToList() ?? new List<EquipmentStatusDto>();

            return View();
        }

        [Authorize(Policy = Permissions.Equipment.View)]
        public async Task<IActionResult> GetEquipments()
        {
            var equipments = await _equipmentService.GetAll(includeProperties: "EquipmentStatus,LabLocation");
            return Json(equipments?.OrderBy(e => e.Name).ToList() ?? new List<EquipmentDto>());
        }

        [Authorize(Policy = Permissions.Equipment.View)]
        public async Task<IActionResult> Edit(int id)
        {
            var equipment = await _equipmentService.Get(e => e.EquipmentId == id, includeProperties: "EquipmentStatus,LabLocation");
            if (equipment == null)
            {
                return NotFound(new { message = "Equipment not found." });
            }
            return Json(equipment);
        }

        [Authorize(Policy = Permissions.Equipment.Add)]
        [Authorize(Policy = Permissions.Equipment.Edit)]
        [HttpPost]
        public async Task<IActionResult> Save(EquipmentDto dto)
        {
            if (!ModelState.IsValid)
                return ValidationErrorResponse();

            bool isEdit = dto.EquipmentId > 0;

            try
            {
                var savedEquipment = isEdit
                ? await _equipmentService.Update(dto)
                : await _equipmentService.Save(dto);

                return Json(new
                {
                    success = true,
                    message = isEdit ? "Equipment updated successfully." : "Equipment added successfully.",
                    isEdit,
                    data = savedEquipment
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
                    message = "An unexpected error occurred while saving the equipment."
                });
            }
        }

        [Authorize(Policy = Permissions.Equipment.Delete)]
        [HttpDelete]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _equipmentService.Delete(id);

            if (!deleted)
            {
                return Json(new
                {
                    success = false,
                    message = "Equipment not found."
                });
            }

            return Json(new
            {
                success = true,
                message = "Equipment deleted successfully."
            });
        }
    }
}
