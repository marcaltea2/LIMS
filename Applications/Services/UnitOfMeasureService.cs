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
    public class UnitOfMeasureService : IUnitOfMeasureService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IActivityLoggerService _activityLoggerService;

        public UnitOfMeasureService(IUnitOfWork unitOfWork, IMapper mapper, IActivityLoggerService activityLoggerService)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _activityLoggerService = activityLoggerService;
        }
        public async Task<IEnumerable<UnitOfMeasureDto>?> GetAll(Expression<Func<UnitOfMeasure, bool>>? filter = null, string? includeProperties = null)
        {
            var unitOfMeasures = await _unitOfWork.UnitOfMeasure.GetAll(filter, includeProperties);

            if (unitOfMeasures == null)
            {
                return null;
            }

            return _mapper.Map<IEnumerable<UnitOfMeasureDto>>(unitOfMeasures);
        }

        public async Task<UnitOfMeasureDto?> Get(Expression<Func<UnitOfMeasure, bool>> filter, string? includeProperties = null)
        {
            var unitOfMeasure = await _unitOfWork.UnitOfMeasure.Get(filter, includeProperties);

            if (unitOfMeasure == null)
            {
                return null;
            }

            return _mapper.Map<UnitOfMeasureDto>(unitOfMeasure);
        }
    }
}
