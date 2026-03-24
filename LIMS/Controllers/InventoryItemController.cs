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
    public class InventoryItemController : BaseController
    {
        private readonly IInventoryItemService _inventoryItemService;
        private readonly IInventoryItemCategoryService _inventoryItemCategoryService;

        public InventoryItemController(IInventoryItemService inventoryItemService, IInventoryItemCategoryService inventoryItemCategoryService)
        {
            _inventoryItemService = inventoryItemService;
            _inventoryItemCategoryService = inventoryItemCategoryService;
        }

        [Authorize(Policy = Permissions.InventoryItem.View)]
        public async Task<IActionResult> Index()
        {
            var categories = await _inventoryItemCategoryService.GetAll();
            ViewBag.Categories = categories?.OrderBy(c => c.CategoryName).ToList() ?? new List<InventoryItemCategoryDto>();

            return View();
        }

        [Authorize(Policy = Permissions.InventoryItem.View)]
        public async Task<IActionResult> GetItems()
        {
            var items = await _inventoryItemService.GetAll(includeProperties: "InventoryItemCategory");
            return Json(items?.OrderBy(i => i.Name).ToList() ?? new List<InventoryItemDto>());
        }

        [Authorize(Policy = Permissions.InventoryItem.View)]
        public async Task<IActionResult> Edit(int id)
        {
            var item = await _inventoryItemService.Get(i => i.ItemId == id, includeProperties: "InventoryItemCategory");
            if (item == null)
            {
                return NotFound(new { message = "Item not found." });
            }
            return Json(item);
        }

        [Authorize(Policy = Permissions.InventoryItem.Add)]
        [Authorize(Policy = Permissions.InventoryItem.Edit)]
        [HttpPost]
        public async Task<IActionResult> Save(InventoryItemDto dto)
        {
            if (!ModelState.IsValid)
                return ValidationErrorResponse();

            bool isEdit = dto.ItemId > 0;

            try
            {
                var savedItem = isEdit
                ? await _inventoryItemService.Update(dto)
                : await _inventoryItemService.Save(dto);

                return Json(new
                {
                    success = true,
                    message = isEdit ? "Item updated successfully." : "Item added successfully.",
                    isEdit,
                    data = savedItem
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
                    message = "An unexpected error occurred while saving the item."
                });
            }
        }

        [Authorize(Policy = Permissions.InventoryItem.Delete)]
        [HttpDelete]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _inventoryItemService.Delete(id);

            if (!deleted)
            {
                return Json(new
                {
                    success = false,
                    message = "Item not found."
                });
            }

            return Json(new
            {
                success = true,
                message = "Item deleted successfully."
            });
        }
    }
}
