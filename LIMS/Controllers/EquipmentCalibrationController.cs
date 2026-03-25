using Applications.Interfaces;
using Common.Helpers.Models;
using Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LIMS.Controllers
{
    [Authorize(Roles = $"{RoleNames.Admin},{RoleNames.Tester},{RoleNames.Certifier},{RoleNames.Approver}, {RoleNames.OIC}")]
    public class EquipmentCalibrationController : Controller
    {
        private readonly IEquipmentService _equipmentService;

        public EquipmentCalibrationController(IEquipmentService equipmentService)
        {
            _equipmentService = equipmentService;
        }

        [Authorize(Policy = Permissions.Calibration.View)]
        public IActionResult Index()
        {
            return View();
        }

        [Authorize(Policy = Permissions.Calibration.View)]
        public async Task<IActionResult> GetEquipmentsCalibration()
        {
            var equipments = await _equipmentService.GetEquipmentsLatestCalibration();

            return Json(equipments.OrderBy(e => e.LatestCalibrationDate));
        }
    }
}
