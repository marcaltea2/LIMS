using Applications.DTOs;
using Applications.Interfaces;
using AutoMapper;
using Common.Helpers;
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
    public class ProductTypeService : IProductTypeService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IActivityLoggerService _activityLoggerService;

        public ProductTypeService(IUnitOfWork unitOfWork, IMapper mapper, IActivityLoggerService activityLoggerService)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _activityLoggerService = activityLoggerService;
        }

        public async Task<ProductTypeDto> Save(ProductTypeDto dto)
        {
            var existingProductType = await _unitOfWork.ProductType.Get(c => c.ProductTypeName == dto.ProductTypeName);

            DuplicateValidator.ValidateDuplicate(existingProductType, "ProducType", dto.ProductTypeName, x => x.IsActive);

            var productType = _mapper.Map<ProductType>(dto);

            _unitOfWork.ProductType.Add(productType);

            await _unitOfWork.Save();

            await _activityLoggerService.LogInfoAsync("Product Type/Save", $"Product Type {dto.ProductTypeName} has been created.");

            return _mapper.Map<ProductTypeDto>(productType);
        }

        public async Task<ProductTypeDto> Update(ProductTypeDto dto)
        {
            var duplicate = await _unitOfWork.ProductType.Get(c =>
                c.ProductTypeName == dto.ProductTypeName &&
                c.ProductTypeId != dto.ProductTypeId);

            DuplicateValidator.ValidateDuplicate(duplicate, "ProductType", dto.ProductTypeName, x => x.IsActive);

            var productType = _mapper.Map<ProductType>(dto);

            _unitOfWork.ProductType.Update(productType);

            await _unitOfWork.Save();

            await _activityLoggerService.LogInfoAsync("Product Type/Update", $"Product Type {dto.ProductTypeName} has been updated.");

            return _mapper.Map<ProductTypeDto>(productType);
        }

        public async Task<bool> Delete(int id)
        {
            var productType = await _unitOfWork.ProductType.Get(c => c.ProductTypeId == id);

            if (productType == null)
            {
                return false;
            }

            _unitOfWork.ProductType.SoftRemove(productType!);

            await _unitOfWork.Save();

            await _activityLoggerService.LogInfoAsync("Product Type/Delete", $"Product Type {productType.ProductTypeName} has been deleted.");

            return true;
        }

        public async Task<IEnumerable<ProductTypeDto>?> GetAll(Expression<Func<ProductType, bool>>? filter = null)
        {
            var productTypes = await _unitOfWork.ProductType.GetAll(filter, null);

            if (productTypes == null)
            {
                return null;
            }

            return _mapper.Map<IEnumerable<ProductTypeDto>>(productTypes);
        }

        public async Task<ProductTypeDto?> Get(Expression<Func<ProductType, bool>> filter, string? includeProperties = null)
        {
            var productType = await _unitOfWork.ProductType.Get(filter, includeProperties);

            if (productType == null)
            {
                return null;
            }

            return _mapper.Map<ProductTypeDto>(productType);
        }
    }
}
