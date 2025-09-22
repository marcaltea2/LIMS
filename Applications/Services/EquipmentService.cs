using Applications.DTOs;
using Applications.Interfaces;
using AutoMapper;
using Common.Helpers;
using Common.Helpers.Models;
using Data_Access.Repositories;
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
    public class EquipmentService : IEquipmentService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IActivityLoggerService _activityLoggerService;

        public EquipmentService(IUnitOfWork unitOfWork, IMapper mapper, IActivityLoggerService activityLoggerService)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _activityLoggerService = activityLoggerService;
        }

        public async Task<EquipmentDto> Save(EquipmentDto dto)
        {
            var existingEquipment = await _unitOfWork.Equipment.Get(e => e.Name == dto.Name);

            DuplicateValidator.ValidateDuplicate(existingEquipment, "Equipment", dto.Name, x => x.IsActive);

            var equipment = _mapper.Map<Equipment>(dto);

            _unitOfWork.Equipment.Add(equipment);

            await _unitOfWork.Save();

            var savedEquipment = (await _unitOfWork.Equipment.Get(e => e.EquipmentId == equipment.EquipmentId, includeProperties: "EquipmentStatus,LabLocation"))!;

            await _activityLoggerService.LogInfoAsync("Equipment/Save", $"Equipment {dto.Name} has been created.");

            return _mapper.Map<EquipmentDto>(equipment);
        }

        public async Task<EquipmentDto> Update(EquipmentDto dto)
        {
            // Check for duplicates, excluding the current product
            var duplicate = await _unitOfWork.Equipment.Get(e =>
                e.Name == dto.Name &&
                e.EquipmentId != dto.EquipmentId);

            DuplicateValidator.ValidateDuplicate(duplicate, "Equipment", dto.Name, x => x.IsActive);

            var equipment = _mapper.Map<Equipment>(dto);

            _unitOfWork.Equipment.Update(equipment);

            await _unitOfWork.Save();

            var savedEquipment = (await _unitOfWork.Equipment.Get(e => e.EquipmentId == equipment.EquipmentId, includeProperties: "EquipmentStatus,LabLocation"))!;

            await _activityLoggerService.LogInfoAsync("Equipment/Update", $"Equipment {dto.Name} has been updated.");

            return _mapper.Map<EquipmentDto>(equipment);
        }

        public async Task<bool> Delete(int id)
        {
            var equipment = await _unitOfWork.Equipment.Get(e => e.EquipmentId == id);

            if (equipment == null)
            {
                return false;
            }

            _unitOfWork.Equipment.SoftRemove(equipment);

            await _unitOfWork.Save();

            await _activityLoggerService.LogInfoAsync("Equipment/Delete", $"Equipment {equipment.Name} has been deleted.");

            return true;
        }

        public async Task<EquipmentDto?> Get(Expression<Func<Equipment, bool>> filter, string? includeProperties = null)
        {
            var equipment = await _unitOfWork.Equipment.Get(filter, includeProperties);

            if (equipment == null)
            {
                return null;
            }

            return _mapper.Map<EquipmentDto>(equipment);
        }

        public async Task<IEnumerable<EquipmentDto>?> GetAll(Expression<Func<Equipment, bool>>? filter = null, string? includeProperties = null)
        {
            var equipments = await _unitOfWork.Equipment.GetAll(filter, includeProperties);

            if (equipments == null)
            {
                return null;
            }

            return _mapper.Map<IEnumerable<EquipmentDto>>(equipments);
        }

        public async Task<int> GetEquipmentCount(Expression<Func<Equipment, bool>>? filter = null, string? includeProperties = null)
        {
            var equipments = await _unitOfWork.Equipment.GetAll(filter, includeProperties);

            return equipments?.Count() ?? 0;
        }

        public async Task<IEnumerable<EquipmentCalibration>> GetEquipmentsLatestCalibration()
        {
            var equipments = await _unitOfWork.Equipment.GetEquipmentsLatestCalibration();

            return equipments;
        }
    }
}
