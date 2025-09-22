using Applications.Interfaces;
using Common.Helpers.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LIMS.Controllers
{
    [Authorize(Roles = RoleNames.Admin)]
    public class EquipmentCalibrationController : Controller
    {
        private readonly IEquipmentService _equipmentService;

        public EquipmentCalibrationController(IEquipmentService equipmentService)
        {
            _equipmentService = equipmentService;
        }

        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> GetEquipmentsCalibration()
        {
            var equipments = await _equipmentService.GetEquipmentsLatestCalibration();

            return Json(equipments.OrderBy(e => e.LatestCalibrationDate));
        }
    }
}
