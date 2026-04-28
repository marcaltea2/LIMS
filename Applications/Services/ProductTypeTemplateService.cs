using Applications.DTOs;
using Applications.Interfaces;
using AutoMapper;
using Common.Helpers;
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
    public class ProductTypeTemplateService : IProductTypeTemplateService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public ProductTypeTemplateService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<IEnumerable<ProductTypeTemplateDto>?> GetAll(Expression<Func<ProductTypeTemplate, bool>>? filter = null, string? includeProperties = null)
        {
            var templates = await _unitOfWork.ProductTypeTemplate.GetAll(filter, includeProperties);

            if (templates == null)
            {
                return null;
            }

            return _mapper.Map<IEnumerable<ProductTypeTemplateDto>>(templates);
        }

        public async Task SaveTemplates(int productTypeId, int testPropertyCategoryId, IEnumerable<TemplateRow> templates)
        {
            await _unitOfWork.ProductTypeTemplate.SaveTemplates(productTypeId, testPropertyCategoryId, templates);
        }
    }
}
    