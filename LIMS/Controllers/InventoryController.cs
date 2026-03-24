using Applications.Interfaces;
using Common.Helpers.Models;
using Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LIMS.Controllers
{
    [Authorize(Roles = $"{RoleNames.Admin},{RoleNames.Tester},{RoleNames.Certifier},{RoleNames.Approver}, {RoleNames.OIC}")]
    public class InventoryController : Controller
    {
        private readonly IInventoryTransactionService _inventoryTransactionService;

        public InventoryController(IInventoryTransactionService inventoryTransactionService)
        {
            _inventoryTransactionService = inventoryTransactionService;
        }

        [Authorize(Policy = Permissions.InventoryTransaction.View)]
        public IActionResult Index(int? categoryId, bool isCritical=false)
        {
            ViewBag.IsCritical = isCritical;
            ViewBag.CategoryId = categoryId;
            return View();
        }

        [Authorize(Policy = Permissions.InventoryTransaction.View)]
        public async Task<IActionResult> GetStocks(int? categoryId, bool isCritical)
        {
            var stocks = isCritical ?
                         await _inventoryTransactionService.GetCriticalItemStocks() :
                         await _inventoryTransactionService.GetAllItemStocks(categoryId);

            return Json(stocks?.OrderByDescending(s => s.IsCritical).ToList() ?? new List<ItemStock>());
        }
    }
}
