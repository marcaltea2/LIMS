using Applications.DTOs;
using Applications.Interfaces;
using AutoMapper;
using Domain.Entities;
using Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Applications.Services
{
    public class SampleStatusService : ISampleStatusService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public SampleStatusService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<IEnumerable<SampleStatusDto>?> GetAll(Expression<Func<SampleStatus, bool>>? filter = null, string? includeProperties = null)
        {
            var statuses = await _unitOfWork.SampleStatus.GetAll(filter, includeProperties);
            if (statuses == null)
            {
                return null;
            }

            return _mapper.Map<IEnumerable<SampleStatusDto>>(statuses);
        }
    }
}
