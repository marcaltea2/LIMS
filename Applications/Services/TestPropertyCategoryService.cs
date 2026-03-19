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
    public class TestPropertyCategoryService : ITestPropertyCategoryService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IActivityLoggerService _activityLoggerService;

        public TestPropertyCategoryService(IUnitOfWork unitOfWork, IMapper mapper, IActivityLoggerService activityLoggerService)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _activityLoggerService = activityLoggerService;
        }

        public async Task<TestPropertyCategoryDto> Save(TestPropertyCategoryDto dto)
        {
            var existingTestPropertyCategory = await _unitOfWork.TestPropertyCategory.Get(c => c.TestPropertyCategoryName == dto.TestPropertyCategoryName);

            DuplicateValidator.ValidateDuplicate(existingTestPropertyCategory, "TestPropertyCategory", dto.TestPropertyCategoryName, x => x.IsActive);

            var testPropertyCategory = _mapper.Map<TestPropertyCategory>(dto);

            _unitOfWork.TestPropertyCategory.Add(testPropertyCategory);

            await _unitOfWork.Save();

            testPropertyCategory.ProductType = (await _unitOfWork.ProductType.Get(pt => pt.ProductTypeId == dto.ProductTypeId))!;

            await _activityLoggerService.LogInfoAsync("Test Property Category/Save", $"Test Property Category {dto.TestPropertyCategoryName} has been created.");

            return _mapper.Map<TestPropertyCategoryDto>(testPropertyCategory);
        }

        public async Task<TestPropertyCategoryDto> Update(TestPropertyCategoryDto dto)
        {
            var duplicate = await _unitOfWork.TestPropertyCategory.Get(c =>
                c.TestPropertyCategoryName == dto.TestPropertyCategoryName &&
                c.TestPropertyCategoryId != dto.TestPropertyCategoryId);

            DuplicateValidator.ValidateDuplicate(duplicate, "TestPropertyCategory", dto.TestPropertyCategoryName, x => x.IsActive);

            var testPropertyCategory = _mapper.Map<TestPropertyCategory>(dto);

            _unitOfWork.TestPropertyCategory.Update(testPropertyCategory);

            await _unitOfWork.Save();

            testPropertyCategory.ProductType = (await _unitOfWork.ProductType.Get(pt => pt.ProductTypeId == dto.ProductTypeId))!;

            await _activityLoggerService.LogInfoAsync("Test Property Category/Update", $"Test Property Category {dto.TestPropertyCategoryName} has been updated.");

            return _mapper.Map<TestPropertyCategoryDto>(testPropertyCategory);
        }

        public async Task<bool> Delete(int id)
        {
            var testPropertyCategory = await _unitOfWork.TestPropertyCategory.Get(c => c.TestPropertyCategoryId == id);

            if (testPropertyCategory == null)
            {
                return false;
            }

            _unitOfWork.TestPropertyCategory.SoftRemove(testPropertyCategory!);

            await _unitOfWork.Save();

            await _activityLoggerService.LogInfoAsync("Test Property Category/Delete", $"Test Property Category{testPropertyCategory.TestPropertyCategoryName} has been deleted.");

            return true;
        }

        public async Task<IEnumerable<TestPropertyCategoryDto>?> GetAll(Expression<Func<TestPropertyCategory, bool>>? filter = null, string? includeProperties = null)
        {
            var testPropertyCategory = await _unitOfWork.TestPropertyCategory.GetAll(filter, includeProperties);

            if (testPropertyCategory == null)
            {
                return null;
            }

            return _mapper.Map<IEnumerable<TestPropertyCategoryDto>>(testPropertyCategory);
        }

        public async Task<TestPropertyCategoryDto?> Get(Expression<Func<TestPropertyCategory, bool>> filter, string? includeProperties = null)
        {
            var testPropertyCategory = await _unitOfWork.TestPropertyCategory.Get(filter, includeProperties);

            if (testPropertyCategory == null)
            {
                return null;
            }

            return _mapper.Map<TestPropertyCategoryDto>(testPropertyCategory);
        }
    }
}
