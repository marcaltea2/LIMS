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
    public class TestPropertyService : ITestPropertyService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IActivityLoggerService _activityLoggerService;

        public TestPropertyService(IUnitOfWork unitOfWork, IMapper mapper, IActivityLoggerService activityLoggerService)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _activityLoggerService = activityLoggerService;
        }

        public async Task<TestPropertyDto> Save(TestPropertyDto dto)
        {
            var existingTestProperty = await _unitOfWork.TestProperty.Get(c => c.TestPropertyName == dto.TestPropertyName);

            DuplicateValidator.ValidateDuplicate(existingTestProperty, "TestProperty", dto.TestPropertyName, x => x.IsActive);

            var testProperty = _mapper.Map<TestProperty>(dto);

            _unitOfWork.TestProperty.Add(testProperty);

            await _unitOfWork.Save();

            testProperty.TestPropertyMethod = (await _unitOfWork.TestPropertyMethod.Get(pt => pt.TestPropertyMethodId == dto.TestPropertyMethodId))!;
            testProperty.TestPropertyCategory = (await _unitOfWork.TestPropertyCategory.Get(pt => pt.TestPropertyCategoryId == dto.TestPropertyCategoryId))!;

            await _activityLoggerService.LogInfoAsync("Test Property/Save", $"Test Property {dto.TestPropertyName} has been created.");

            return _mapper.Map<TestPropertyDto>(testProperty);
        }

        public async Task<TestPropertyDto> Update(TestPropertyDto dto)
        {
            var duplicate = await _unitOfWork.TestProperty.Get(c =>
                c.TestPropertyName == dto.TestPropertyName &&
                c.TestPropertyId != dto.TestPropertyId);

            DuplicateValidator.ValidateDuplicate(duplicate, "TestProperty", dto.TestPropertyName, x => x.IsActive);

            var testProperty = _mapper.Map<TestProperty>(dto);

            _unitOfWork.TestProperty.Update(testProperty);

            await _unitOfWork.Save();

            testProperty.TestPropertyMethod = (await _unitOfWork.TestPropertyMethod.Get(pt => pt.TestPropertyMethodId == dto.TestPropertyMethodId))!;
            testProperty.TestPropertyCategory = (await _unitOfWork.TestPropertyCategory.Get(pt => pt.TestPropertyCategoryId == dto.TestPropertyCategoryId))!;

            await _activityLoggerService.LogInfoAsync("Test Property/Update", $"Test Property {dto.TestPropertyName} has been updated.");

            return _mapper.Map<TestPropertyDto>(testProperty);
        }

        public async Task<bool> Delete(int id)
        {
            var testProperty = await _unitOfWork.TestProperty.Get(c => c.TestPropertyId == id);

            if (testProperty == null)
            {
                return false;
            }

            _unitOfWork.TestProperty.SoftRemove(testProperty!);

            await _unitOfWork.Save();

            await _activityLoggerService.LogInfoAsync("Test Property/Delete", $"Test Property {testProperty.TestPropertyName} has been deleted.");

            return true;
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

        public async Task<TestPropertyDto?> Get(Expression<Func<TestProperty, bool>> filter, string? includeProperties = null)
        {
            var testProperty = await _unitOfWork.TestProperty.Get(filter, includeProperties);

            if (testProperty == null)
            {
                return null;
            }

            return _mapper.Map<TestPropertyDto>(testProperty);
        }
    }
}
