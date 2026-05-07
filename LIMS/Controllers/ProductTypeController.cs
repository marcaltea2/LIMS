using Applications.DTOs;
using Applications.Interfaces;
using Applications.Services;
using Common.Helpers.Models;
using Domain.Constants;
using Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LIMS.Controllers
{
    [Authorize(Roles = RoleNames.Admin)]
    public class ProductTypeController : BaseController
    {
        private readonly IProductTypeService _productTypeService;

        public ProductTypeController(IProductTypeService productTypeService)
        {
            _productTypeService = productTypeService;
        }

        [Authorize(Policy = Permissions.ProductType.View)]
        public IActionResult Index()
        {
            return View();
        }

        [Authorize(Policy = Permissions.ProductType.View)]
        [HttpGet]
        public async Task<IActionResult> GetProductTypes()
        {
            var productTypes = await _productTypeService.GetAll() ?? Enumerable.Empty<ProductTypeDto>(); 
            return Json(productTypes?.OrderBy(t => t.ProductTypeName).ToList());
        }

        [Authorize(Policy = Permissions.ProductType.View)]
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var productType = await _productTypeService.Get(c => c.ProductTypeId == id);
            if (productType == null)
            {
                return NotFound(new { message = "Product Type not found." });
            }
            return Json(productType);
        }


        [Authorize(Policy = Permissions.ProductType.Add)]
        [Authorize(Policy = Permissions.ProductType.Edit)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Save(ProductTypeDto dto)
        {
            if (!ModelState.IsValid)
                return ValidationErrorResponse();

            bool isEdit = dto.ProductTypeId > 0;

            try
            {
                var savedProductType = isEdit
               ? await _productTypeService.Update(dto)
               : await _productTypeService.Save(dto);

                return Json(new
                {
                    success = true,
                    message = isEdit ? "Product Type updated successfully." : "Product Type added successfully.",
                    isEdit,
                    data = savedProductType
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
                    message = "An unexpected error occurred while saving the product type."
                });
            }
        }

        [Authorize(Policy = Permissions.ProductType.Delete)]
        [HttpDelete]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _productTypeService.Delete(id);

            if (!deleted)
            {
                return Json(new
                {
                    success = false,
                    message = "Product Type not found."
                });
            }

            if (id == 1) // Technical Lubes should not be deleted
            {
                return Json(new
                {
                    success = false,
                    message = "Default Sample Type cannot be deleted."
                });
            }
            return Json(new
            {
                success = true,
                message = "Product Type deleted successfully."
            });
        }

    }
}
