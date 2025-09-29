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
    public class RequiredTestService : IRequiredTestService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public RequiredTestService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<IEnumerable<RequiredTestDto>?> GetAll(Expression<Func<RequiredTest, bool>>? filter = null)
        {
            var requiredTests = await _unitOfWork.RequiredTest.GetAll(filter);

            if (requiredTests == null)
            {
                return null;
            }

            return _mapper.Map<IEnumerable<RequiredTestDto>>(requiredTests);
        }
    }
}
