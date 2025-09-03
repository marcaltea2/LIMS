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
    public class ProductTypeService : IProductTypeService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public ProductTypeService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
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
    }
}
