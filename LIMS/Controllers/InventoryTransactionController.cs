using Applications.Interfaces;
using Common.Constants;
using Common.Helpers.Models;
using Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LIMS.Controllers
{
    [Authorize(Roles = RoleNames.Admin)]
    public class InventoryTransactionController : BaseController
    {
        private readonly IInventoryTransactionService _inventoryTransactionService;
        private readonly ILabLocationService _labLocationService;

        public InventoryTransactionController(IInventoryTransactionService inventoryTransactionService, ILabLocationService labLocationService)
        {
            _inventoryTransactionService = inventoryTransactionService;
            _labLocationService = labLocationService;
        }

        [Authorize(Policy = Permissions.InventoryTransaction.View)]
        public async Task<IActionResult> Index(int? itemId)
        {
            var labLocations = await _labLocationService.GetAll();
            ViewBag.TransactionTypes = Enum.GetValues(typeof(TransactionType)).Cast<TransactionType>();
            ViewBag.LabLocations = labLocations?.OrderBy(l => l.Name).ToList() ?? null;
            ViewBag.ItemId = itemId;
            return View();
        }

        [Authorize(Policy = Permissions.InventoryTransaction.View)]
        public async Task<JsonResult> GetItemStocks(int itemId)
        {
            var itemStocks = await _inventoryTransactionService.GetAll(i => i.ItemId == itemId, includeProperties:"InventoryItem,LabLocation");
            return Json(new { data = itemStocks?.OrderBy(i => i.TransactionDate) });
        }
    }
}
