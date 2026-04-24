using Applications.DTOs;
using Applications.Interfaces;
using AutoMapper;
using Common.Helpers;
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
        private readonly IActivityLoggerService _activityLoggerService;
        private readonly IFileStorageService _fileStorageService;

        public LabLocationService(IUnitOfWork unitOfWork, IMapper mapper, IActivityLoggerService activityLoggerService, IFileStorageService fileStorageService)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _activityLoggerService = activityLoggerService;
            _fileStorageService = fileStorageService;
        }

        public async Task<LabLocationDto> Save(LabLocationDto dto)
        {
            var existinglabLocation = await _unitOfWork.LabLocation.Get(c => c.Name == dto.Name);

            DuplicateValidator.ValidateDuplicate(existinglabLocation, "LabLocation", dto.Name, x => x.IsActive);

            var labLocation = _mapper.Map<LabLocation>(dto);

            if(dto.Logo != null)
            {
                labLocation.LogoPath = await _fileStorageService.UploadAsync(dto.Logo.OpenReadStream(), dto.Logo.FileName, "lab-logos");
            }

            _unitOfWork.LabLocation.Add(labLocation);

            await _unitOfWork.Save();

            await _activityLoggerService.LogInfoAsync("LabLocation/Save", $"Lab Location {dto.Name} has been created.");

            return _mapper.Map<LabLocationDto>(labLocation);
        }

        public async Task<LabLocationDto> Update(LabLocationDto dto)
        {
            var duplicate = await _unitOfWork.LabLocation.Get(
                c => c.Name == dto.Name && c.LabLocationId != dto.LabLocationId,
                asNoTracking: true);
            DuplicateValidator.ValidateDuplicate(duplicate, "LabLocation", dto.Name, x => x.IsActive);

            var existing = await _unitOfWork.LabLocation.Get(
                c => c.LabLocationId == dto.LabLocationId,
                asNoTracking: true);
            var existingLogoPath = existing?.LogoPath;

            var labLocation = _mapper.Map<LabLocation>(dto);

            if (dto.Logo != null)
            {
                // Replace: delete old, upload new
                if (!string.IsNullOrEmpty(existingLogoPath))
                    await _fileStorageService.DeleteAsync(existingLogoPath);

                labLocation.LogoPath = await _fileStorageService.UploadAsync(
                    dto.Logo.OpenReadStream(), dto.Logo.FileName, "lab-logos");
            }
            else if (string.IsNullOrEmpty(dto.LogoPath))
            {
                // Remove: delete stored file, clear path
                if (!string.IsNullOrEmpty(existingLogoPath))
                    await _fileStorageService.DeleteAsync(existingLogoPath);

                labLocation.LogoPath = null;
            }

            _unitOfWork.LabLocation.Update(labLocation);
            await _unitOfWork.Save();
            await _activityLoggerService.LogInfoAsync("LabLocation/Update", $"Lab Location {dto.Name} has been updated.");
            return _mapper.Map<LabLocationDto>(labLocation);
        }

        public async Task<bool> Delete(int id)
        {
            var labLocation = await _unitOfWork.LabLocation.Get(c => c.LabLocationId == id);

            if (labLocation == null)
            {
                return false;
            }

            _unitOfWork.LabLocation.SoftRemove(labLocation!);

            await _unitOfWork.Save();

            await _activityLoggerService.LogInfoAsync("Lab Location/Delete", $"LabLocation {labLocation.Name} has been deleted.");

            return true;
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
