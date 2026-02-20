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
    public class LabLocationService : ILabLocationService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public LabLocationService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<IEnumerable<LabLocationDto>?> GetAll(Expression<Func<LabLocation, bool>>? filter = null, string? includeProperties = null)
        {
            var labLocations = await _unitOfWork.LabLocation.GetAll(filter, includeProperties);

            if(labLocations == null)
            {
                return null;
            }

            return _mapper.Map<IEnumerable<LabLocationDto>>(labLocations);
        }

        public async Task<LabLocationDto?> Get(Expression<Func<LabLocation, bool>> filter, string? includeProperties = null)
        {
            var labLocation = await _unitOfWork.LabLocation.Get(filter, includeProperties);

            if (labLocation == null)
            {
                return null;
            }

            return _mapper.Map<LabLocationDto>(labLocation);
        }

    }
}
