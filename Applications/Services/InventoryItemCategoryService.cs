using Applications.DTOs;
using Applications.Interfaces;
using AutoMapper;
using Common.Helpers.Models;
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
    public class InventoryItemCategoryService : IInventoryItemCategoryService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public InventoryItemCategoryService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<IEnumerable<InventoryItemCategoryDto>?> GetAll(Expression<Func<InventoryItemCategory, bool>>? filter = null)
        {
            var categories = await _unitOfWork.InventoryItemCategory.GetAll(filter, null);

            if (categories == null)
            {
                return null;
            }

            return _mapper.Map<IEnumerable<InventoryItemCategoryDto>>(categories);
        }

        public async Task<List<InventoryCategorySummary>> GetCategorySummaries()
        {
            return await _unitOfWork.InventoryItemCategory.GetCategorySummaries();
        }
    }
}
