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
    public class TestPropertyMethodService : ITestPropertyMethodService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IActivityLoggerService _activityLoggerService;

        public TestPropertyMethodService(IUnitOfWork unitOfWork, IMapper mapper, IActivityLoggerService activityLoggerService)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _activityLoggerService = activityLoggerService;
        }

        public async Task<TestPropertyMethodDto> Save(TestPropertyMethodDto dto)
        {
            var existingTestPropertyMethod = await _unitOfWork.TestPropertyMethod.Get(c => c.TestPropertyMethodName == dto.TestPropertyMethodName);

            DuplicateValidator.ValidateDuplicate(existingTestPropertyMethod, "TestPropertyMethod", dto.TestPropertyMethodName, x => x.IsActive);

            var testPropertyMethod = _mapper.Map<TestPropertyMethod>(dto);

            _unitOfWork.TestPropertyMethod.Add(testPropertyMethod);

            await _unitOfWork.Save();

            await _activityLoggerService.LogInfoAsync("Test Property Method/Save", $"Test Property Method {dto.TestPropertyMethodName} has been created.");

            return _mapper.Map<TestPropertyMethodDto>(testPropertyMethod);
        }

        public async Task<TestPropertyMethodDto> Update(TestPropertyMethodDto dto)
        {
            var duplicate = await _unitOfWork.TestPropertyMethod.Get(c =>
                c.TestPropertyMethodName == dto.TestPropertyMethodName &&
                c.TestPropertyMethodId != dto.TestPropertyMethodId);

            DuplicateValidator.ValidateDuplicate(duplicate, "TestPropertyMethod", dto.TestPropertyMethodName, x => x.IsActive);

            var testPropertyMethod = _mapper.Map<TestPropertyMethod>(dto);

            _unitOfWork.TestPropertyMethod.Update(testPropertyMethod);

            await _unitOfWork.Save();

            await _activityLoggerService.LogInfoAsync("Test Property Method/Update", $"Test Property Method {dto.TestPropertyMethodName} has been updated.");

            return _mapper.Map<TestPropertyMethodDto>(testPropertyMethod);
        }

        public async Task<bool> Delete(int id)
        {
            var testPropertyMethod = await _unitOfWork.TestPropertyMethod.Get(c => c.TestPropertyMethodId == id);

            if (testPropertyMethod == null)
            {
                return false;
            }

            _unitOfWork.TestPropertyMethod.SoftRemove(testPropertyMethod!);

            await _unitOfWork.Save();

            await _activityLoggerService.LogInfoAsync("Test Property Method/Delete", $"Test Property Method{testPropertyMethod.TestPropertyMethodName} has been deleted.");

            return true;
        }

        public async Task<IEnumerable<TestPropertyMethodDto>?> GetAll(Expression<Func<TestPropertyMethod, bool>>? filter = null, string? includeProperties = null)
        {
            var testPropertyMethods = await _unitOfWork.TestPropertyMethod.GetAll(filter, includeProperties);

            if (testPropertyMethods == null)
            {
                return null;
            }

            return _mapper.Map<IEnumerable<TestPropertyMethodDto>>(testPropertyMethods);
        }

        public async Task<TestPropertyMethodDto?> Get(Expression<Func<TestPropertyMethod, bool>> filter, string? includeProperties = null)
        {
            var testPropertyMethod = await _unitOfWork.TestPropertyMethod.Get(filter, includeProperties);

            if (testPropertyMethod == null)
            {
                return null;
            }

            return _mapper.Map<TestPropertyMethodDto>(testPropertyMethod);
        }

    }
}
