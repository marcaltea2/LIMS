using Applications.DTOs;
using Applications.Interfaces;
using AutoMapper;
using Domain.Entities;
using Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Applications.Services
{
    public class ProductService : IProductService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IAuditLogService _auditLogService;

        public ProductService(IUnitOfWork unitOfWork, IMapper mapper, IAuditLogService auditLogService)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _auditLogService = auditLogService;
        }

        public async Task<ProductDto> Save(ProductDto dto)
        {
            var existingProduct = await _unitOfWork.Product.Get(p => p.ProductName == dto.ProductName);

            if (existingProduct != null)
            {
                throw new InvalidOperationException($"Product '{dto.ProductName}' already exists.");
            }

            var product = _mapper.Map<Product>(dto);

            _unitOfWork.Product.Add(product);

            await _unitOfWork.Save();

            var savedProduct = await _unitOfWork.Product.Get(p => p.ProductId == product.ProductId, includeProperties: "ProductType");

            await _auditLogService.SaveLog(new LogDto
            {
                Action = "Product Save",
                Remarks = $"Product {dto.ProductName} has been created."
            });

            return _mapper.Map<ProductDto>(savedProduct);
        }

        public async Task<ProductDto> Update(ProductDto dto)
        {
            // Check for duplicates, excluding the current product
            var duplicate = await _unitOfWork.Product.Get(p =>
                p.ProductName == dto.ProductName &&
                p.ProductId != dto.ProductId);

            if (duplicate != null)
            {
                throw new InvalidOperationException($"Product '{dto.ProductName}' already exists.");
            }

            var product = _mapper.Map<Product>(dto);

            _unitOfWork.Product.Update(product);

            await _unitOfWork.Save();

            var savedProduct = await _unitOfWork.Product.Get(p => p.ProductId == product.ProductId, includeProperties: "ProductType");

            await _auditLogService.SaveLog(new LogDto
            {
                Action = "Product Update",
                Remarks = $"Product {dto.ProductName} has been updated."
            });

            return _mapper.Map<ProductDto>(savedProduct);
        }

        public async Task<bool> Delete(int id)
        {
            var product = await _unitOfWork.Product.Get(p => p.ProductId == id);

            if (product == null)
            {
                return false;
            }

            _unitOfWork.Product.SoftRemove(product!);

            await _unitOfWork.Save();

            await _auditLogService.SaveLog(new LogDto
            {
                Action = "Product Delete",
                Remarks = $"Product {product.ProductName} has been deleted."
            });

            return true;
        }

        public async Task<ProductDto?> Get(Expression<Func<Product, bool>> filter, string? includeProperties = null)
        {
            var product = await _unitOfWork.Product.Get(filter, includeProperties);
            
            if(product == null)
            {
                return null;
            }

            return _mapper.Map<ProductDto>(product);
        }

        public async Task<IEnumerable<ProductDto>?> GetAll(Expression<Func<Product, bool>>? filter = null, string? includeProperties = null)
        {
            var products = await _unitOfWork.Product.GetAll(filter, includeProperties);

            if (products == null)
            {
                return null;
            }

            return _mapper.Map<IEnumerable<ProductDto>>(products);
        }
    }
}
