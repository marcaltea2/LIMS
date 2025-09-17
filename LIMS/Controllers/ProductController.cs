using Applications.DTOs;
using Applications.Interfaces;
using Common.Helpers.Models;
using Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LIMS.Controllers
{
    [Authorize(Roles = RoleNames.Admin)]
    public class ProductController : BaseController
    {
        private readonly IProductTypeService _productTypeService;
        private readonly IProductService _productService;

        public ProductController(IProductService productService, IProductTypeService productTypeService)
        {
            _productService = productService;
            _productTypeService = productTypeService;
        }

        [Authorize(Policy = Permissions.Product.View)]
        public async Task<IActionResult> Index()
        {
            ViewBag.ProductTypes = await _productTypeService.GetAll();

            return View();
        }

        [Authorize(Policy = Permissions.Product.View)]
        [HttpGet]
        public async Task<IActionResult> GetProducts()
        {
            var products = await _productService.GetAll(includeProperties: "ProductType");
            return Json(products);
        }

        [Authorize(Policy = Permissions.Product.View)]
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var product = await _productService.Get(p => p.ProductId == id, includeProperties: "ProductType");
            if (product == null)
            {
                return NotFound(new { message = "Product not found." });
            }
            return Json(product);
        }

        [Authorize(Policy = Permissions.Product.Add)]
        [Authorize(Policy = Permissions.Product.Edit)]
        [HttpPost]
        public async Task<IActionResult> Save(ProductDto dto)
        {
            if (!ModelState.IsValid)
                return ValidationErrorResponse();

            bool isEdit = dto.ProductId > 0;

            try
            {
                var savedProduct = isEdit
                ? await _productService.Update(dto)
                : await _productService.Save(dto);

                return Json(new
                {
                    success = true,
                    message = isEdit ? "Product updated successfully." : "Product added successfully.",
                    isEdit,
                    data = savedProduct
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
                    message = "An unexpected error occurred while saving the product."
                });
            }
        }

        [Authorize(Policy = Permissions.Product.Delete)]
        [HttpDelete]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _productService.Delete(id);

            if (!deleted)
            {
                return Json(new
                {
                    success = false,
                    message = "Product not found."
                });
            }

            return Json(new
            {
                success = true,
                message = "Product deleted successfully."
            });
        }
    }
}
