using Applications.DTOs;
using Applications.Interfaces;
using Common.Constants;
using Common.Helpers;
using Common.Helpers.Models;
using iText.Layout.Element;
using LIMS.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using System.Security.Claims;

namespace LIMS.Controllers
{
    [Authorize]
    public class DashboardController : Controller
    {
        private readonly ISampleService _sampleService;
        private readonly IInventoryTransactionService _inventoryTransactionService;
        private readonly ILaboratoryTestService _laboratoryTestService;
        private readonly IEquipmentService _equipmentService;
        private readonly IInventoryItemCategoryService _inventoryItemCategoryService;

        public DashboardController(ISampleService sampleService, 
                                   IInventoryTransactionService inventoryTransactionService, 
                                   ILaboratoryTestService laboratoryTestService, 
                                   IEquipmentService equipmentService,
                                   IInventoryItemCategoryService inventoryItemCategoryService)
        {
            _sampleService = sampleService;
            _inventoryTransactionService = inventoryTransactionService;
            _laboratoryTestService = laboratoryTestService;
            _equipmentService = equipmentService;
            _inventoryItemCategoryService = inventoryItemCategoryService;
        }

        public async Task<IActionResult> Index()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> GetDashboardData()
        {
            var userId = int.Parse(User.GetUserId() ?? "0");
            var clientId = User.GetClientId();
            var role = User.GetUserRole() ?? string.Empty;
           
            var counts = await GetCounts(userId, clientId, role);

            object categories = Array.Empty<object>();
            if (!role.Equals(RoleNames.Client, StringComparison.OrdinalIgnoreCase))
            {
                categories = await _inventoryItemCategoryService.GetCategorySummaries();
            }

            return Json(new
            {
                Counts = counts,
                Categories = categories
            });
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        
        private async Task<DashboardCounts> GetCounts(int? userId, int? clientId, string role)
        {
            if (role == RoleNames.Client)
                userId = null;
            else
                clientId = null;

            var counts = await _laboratoryTestService.GetDashboardCount(userId, clientId, role);
            
            return counts;
        }
    }
}
