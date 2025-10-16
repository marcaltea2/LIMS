using Applications.DTOs;
using Applications.Interfaces;
using Applications.Services;
using Common.Constants;
using Common.Helpers.Models;
using Domain.Constants;
using LIMS.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace LIMS.Controllers
{
    [Authorize(Roles = $"{RoleNames.Admin},{RoleNames.Tester},{RoleNames.Certifier},{RoleNames.Approver}")]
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
        public async Task<IActionResult> Index(int? itemId, string itemName)
        {
            var labLocations = await _labLocationService.GetAll();
            ViewBag.TransactionTypes = new List<SelectListItem>
            {
                new SelectListItem { Value = "0", Text = "In" },
                new SelectListItem { Value = "1", Text = "Out" }
            };
            ViewBag.LabLocations = labLocations?.OrderBy(l => l.Name).ToList() ?? null;
            ViewBag.ItemId = itemId;
            ViewBag.ItemName = itemName;

            var transaction = new InventoryTransactionDto
            {
                TransactionDate = DateTime.Now,
                ItemId = itemId ?? 0,
            };
            return View(transaction);
        }

        [Authorize(Policy = Permissions.InventoryTransaction.View)]
        public async Task<IActionResult> GetItemStocks(int itemId)
        {
            var itemStocks = await _inventoryTransactionService.GetAll(i => i.ItemId == itemId, includeProperties:"InventoryItem,LabLocation");

            var result = itemStocks?
                .OrderBy(i => i.TransactionDate)
                .Select(i => new {
                    i.TransactionId,
                    i.TransactionDate,
                    i.TransactionType,
                    i.Quantity,
                    InventoryItem = new { i.InventoryItem.ItemId, i.InventoryItem.Name },
                    LabLocation = new { i.LabLocation.LabLocationId, i.LabLocation.Name }
                })
        .ToList();

            return Json(result);
        }

        [Authorize(Policy = Permissions.InventoryTransaction.View)]
        public async Task<IActionResult> Edit(int id)
        {
            var transaction = await _inventoryTransactionService.Get(t => t.TransactionId == id, includeProperties: "LabLocation");
            if (transaction == null)
            {
                return NotFound(new { message = "Transaction not found." });
            }
            return Json(transaction);
        }

        [Authorize(Policy = Permissions.InventoryTransaction.Add)]
        [Authorize(Policy = Permissions.InventoryTransaction.Edit)]
        [HttpPost]
        public async Task<IActionResult> Save(InventoryTransactionDto dto)
        {
            if (!ModelState.IsValid)
                return ValidationErrorResponse();

            bool isEdit = dto.TransactionId > 0;

            try
            {
                var (transaction, latestQuantity, isCritical) = isEdit
                                                                ? await _inventoryTransactionService.Update(dto)
                                                                : await _inventoryTransactionService.Save(dto);

                return Json(new
                {
                    success = true,
                    message = isEdit ? "Transaction updated successfully." : "Transaction added successfully.",
                    isEdit,
                    data = transaction,
                    latestQuantity,
                    isCritical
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
                    message = "An unexpected error occurred while saving the transaction."
                });
            }
        }

        [Authorize(Policy = Permissions.InventoryTransaction.Delete)]
        [HttpDelete]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _inventoryTransactionService.Delete(id);

            if (!deleted)
            {
                return Json(new
                {
                    success = false,
                    message = "Transaction not found."
                });
            }

            return Json(new
            {
                success = true,
                message = "Transaction deleted successfully."
            });
        }

        [HttpPost]
        public async Task<IActionResult> SendEmailCritical([FromBody] InventoryRequest request)
        {
            try
            {
                await _inventoryTransactionService.SendEmailInventoryCrticialLevel(request.Item, request.Qty);

                return Json(new
                {
                    success = true,
                    message = "Inventory transaction saved and critical level email sent successfully."
                });
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = $"Failed to send email: {ex.Message}"
                });
            }
        }
    }
}
