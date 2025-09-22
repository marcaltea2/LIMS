using Applications.DTOs;
using Applications.Interfaces;
using AutoMapper;
using Common.Helpers;
using Domain.Entities;
using Domain.Interfaces;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Applications.Services
{
    public class CalibrationService : ICalibrationService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IActivityLoggerService _activityLoggerService;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public CalibrationService(IUnitOfWork unitOfWork, IMapper mapper, IActivityLoggerService activityLoggerService, IHttpContextAccessor httpContextAccessor)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _activityLoggerService = activityLoggerService;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<CalibrationDto> Save(CalibrationDto dto)
        {
            var calibration = _mapper.Map<Calibration>(dto);

            calibration.CreatedById = int.Parse(_httpContextAccessor.HttpContext?.User.GetUserId() ?? "0");
            calibration.CreatedDate = DateTime.UtcNow;

            _unitOfWork.Calibration.Add(calibration);

            await _unitOfWork.Save();

            calibration.Equipment = (await _unitOfWork.Equipment.Get(e => e.EquipmentId == calibration.EquipmentId))!;

            await _activityLoggerService.LogInfoAsync("Calibration/Save", $"Calibration has been created.");

            return _mapper.Map<CalibrationDto>(calibration);
        }

        public async Task<CalibrationDto> Update(CalibrationDto dto)
        {
            var calibration = _mapper.Map<Calibration>(dto);

            calibration.ModifiedById = int.Parse(_httpContextAccessor.HttpContext?.User.GetUserId() ?? "0");
            calibration.ModifiedDate = DateTime.UtcNow;

            await _unitOfWork.Calibration.UpdateCalibration(calibration);

            await _unitOfWork.Save();

            calibration.Equipment = (await _unitOfWork.Equipment.Get(e => e.EquipmentId == calibration.EquipmentId))!;

            await _activityLoggerService.LogInfoAsync("Calibration/Update", $"Calibration has been updated.");

            return _mapper.Map<CalibrationDto>(calibration);
        }

        public async Task<bool> Delete(int id)
        {
            var calibration = await _unitOfWork.Calibration.Get(c => c.CalibrationId == id);

            if (calibration == null)
            {
                return false;
            }

            _unitOfWork.Calibration.SoftRemove(calibration!);

            await _unitOfWork.Save();

            await _activityLoggerService.LogInfoAsync("Calibration/Delete", $"Calibration has been deleted.");

            return true;
        }

        public async Task<CalibrationDto?> Get(Expression<Func<Calibration, bool>> filter, string? includeProperties = null)
        {
            var calibration = await _unitOfWork.Calibration.Get(filter, includeProperties);

            if (calibration == null)
            {
                return null;
            }

            return _mapper.Map<CalibrationDto>(calibration);
        }

        public async Task<IEnumerable<CalibrationDto>?> GetAll(Expression<Func<Calibration, bool>>? filter = null, string? includeProperties = null)
        {
            var calibrations = await _unitOfWork.Calibration.GetAll(filter, includeProperties);

            if (calibrations == null)
            {
                return null;
            }

            return _mapper.Map<IEnumerable<CalibrationDto>>(calibrations);
        }
    }
}
