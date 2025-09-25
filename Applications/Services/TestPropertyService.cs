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
    public class TestPropertyService : ITestPropertyService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public TestPropertyService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<IEnumerable<TestPropertyDto>?> GetAll(Expression<Func<TestProperty, bool>>? filter = null, string? includeProperties = null)
        {
            var properties = await _unitOfWork.TestProperty.GetAll(filter, includeProperties);

            if (properties == null)
            {
                return null;
            }

            return _mapper.Map<IEnumerable<TestPropertyDto>>(properties);
        }
    }
}
