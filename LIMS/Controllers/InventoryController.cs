using Applications.Interfaces;
using Common.Helpers.Models;
using Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LIMS.Controllers
{
    [Authorize(Roles = RoleNames.Admin)]
    public class InventoryController : Controller
    {
        private readonly IInventoryTransactionService _inventoryTransactionService;

        public InventoryController(IInventoryTransactionService inventoryTransactionService)
        {
            _inventoryTransactionService = inventoryTransactionService;
        }

        [Authorize(Policy = Permissions.InventoryTransaction.View)]
        public IActionResult Index(bool isCritical=false)
        {
            ViewBag.IsCritical = isCritical;
            return View();
        }

        [Authorize(Policy = Permissions.InventoryTransaction.View)]
        public async Task<IActionResult> GetStocks(bool isCritical)
        {
            var stocks = isCritical ?
                         await _inventoryTransactionService.GetCriticalItemStocks() :
                         await _inventoryTransactionService.GetAllItemStocks();

            return Json(stocks?.OrderByDescending(s => s.IsCritical).ToList() ?? new List<ItemStock>());
        }
    }
}
