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
    public class EquipmentStatusService : IEquipmentStatusService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public EquipmentStatusService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<IEnumerable<EquipmentStatusDto>?> GetAll(Expression<Func<EquipmentStatus, bool>>? filter = null)
        {
            var statuses = await _unitOfWork.EquipmentStatus.GetAll(filter, null);

            if (statuses == null)
            {
                return null;
            }

            return _mapper.Map<IEnumerable<EquipmentStatusDto>>(statuses);
        }
    }
}

