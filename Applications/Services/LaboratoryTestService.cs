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
    public class LaboratoryTestService : ILaboratoryTestService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IActivityLoggerService _activityLoggerService;

        public LaboratoryTestService(IUnitOfWork unitOfWork, IMapper mapper, IHttpContextAccessor httpContextAccessor, IActivityLoggerService activityLoggerService)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _httpContextAccessor = httpContextAccessor;
            _activityLoggerService = activityLoggerService;
        }

        public async Task<LaboratoryTestDto> Save(LaboratoryTestDto dto)
        {
            var laboratoryTest = _mapper.Map<LaboratoryTest>(dto);

            laboratoryTest.LTRNumber = await _unitOfWork.LaboratoryTest.GenerateLTRNumber();
            laboratoryTest.Sample = null!;
            laboratoryTest.TestedById = int.Parse(_httpContextAccessor.HttpContext?.User.GetUserId() ?? "0");
            laboratoryTest.CreatedBy = int.Parse(_httpContextAccessor.HttpContext?.User.GetUserId() ?? "0");
            laboratoryTest.CreatedDate = DateTime.UtcNow;

            await _unitOfWork.Sample.UpdateStatus(laboratoryTest.SampleId, 2); // Tested
            _unitOfWork.LaboratoryTest.Add(laboratoryTest);
            await _unitOfWork.Save();

            await _activityLoggerService.LogInfoAsync("LaboratoryTest/Save", "Laboratory Test has been created.");
           
            return _mapper.Map<LaboratoryTestDto>(laboratoryTest);
        }

        public async Task<LaboratoryTestDto> Update(LaboratoryTestDto dto)
        {
            var laboratoryTest = _mapper.Map<LaboratoryTest>(dto);

            laboratoryTest.ModifiedBy = int.Parse(_httpContextAccessor.HttpContext?.User.GetUserId() ?? "0");
            laboratoryTest.ModifiedDate = DateTime.UtcNow;

            laboratoryTest = await _unitOfWork.LaboratoryTest.UpdateLabTest(laboratoryTest);
            await _unitOfWork.Save();

            await _activityLoggerService.LogInfoAsync("LaboratoryTest/Update", "Laboratory Test has been updated.");
                        
            return _mapper.Map<LaboratoryTestDto>(laboratoryTest);
        }

        public async Task<bool> CertifyLabTest(int id)
        {
            var userId = int.Parse(_httpContextAccessor.HttpContext?.User.GetUserId() ?? "0");

           var result = await _unitOfWork.LaboratoryTest.CertifyLabTest(id, userId);

            if (result)
            {
                await _unitOfWork.Save();

                await _activityLoggerService.LogInfoAsync("LaboratoryTest/CertifyLabTest", "Laboratory Test has been certified.");                
            }

            return result;
        }

        public async Task<bool> ApproveLabTest(int id)
        {
            var userId = int.Parse(_httpContextAccessor.HttpContext?.User.GetUserId() ?? "0");

            var result = await _unitOfWork.LaboratoryTest.ApproveLabTest(id, userId);

            if (result)
            {
                await _unitOfWork.Save();

                await _activityLoggerService.LogInfoAsync("LaboratoryTest/ApproveLabTest", "Laboratory Test has been approved.");
            }

            return result;
        }

        public async Task<bool> ArchiveLabTest(int id)
        {
            var userId = int.Parse(_httpContextAccessor.HttpContext?.User.GetUserId() ?? "0");

            var result = await _unitOfWork.LaboratoryTest.ArchiveLabTest(id, userId);

            if (result)
            {
                await _unitOfWork.Save();

                await _activityLoggerService.LogInfoAsync("LaboratoryTest/ArchiveLabTest", "Laboratory Test has been archived.");
            }

            return result;
        }

        public async Task<bool> ArchiveLabTests(List<int> ids)
        {
            var userId = int.Parse(_httpContextAccessor.HttpContext?.User.GetUserId() ?? "0");

            var result = await _unitOfWork.LaboratoryTest.ArchiveLabTests(ids, userId);

            if (result)
            {
                await _unitOfWork.Save();

                await _activityLoggerService.LogInfoAsync("LaboratoryTest/ArchiveLabTests", "Group of Laboratory Test has been archived.");                
            }

            return result;
        }

        public async Task<bool> Delete(int id)
        {
            var laboratoryTest = await _unitOfWork.LaboratoryTest.Get(l => l.LabTestId == id);

            if (laboratoryTest == null)
            {
                return false;
            }

            laboratoryTest.ModifiedBy = int.Parse(_httpContextAccessor.HttpContext?.User.GetUserId() ?? "0");
            laboratoryTest.ModifiedDate = DateTime.UtcNow;

            _unitOfWork.LaboratoryTest.SoftRemove(laboratoryTest);

            await _unitOfWork.Save();

            await _activityLoggerService.LogInfoAsync("LaboratoryTest/DeleteLabTest", "Group of Laboratory Test has been deleted.");          

            return true;
        }

        public async Task<LaboratoryTestDto?> Get(Expression<Func<LaboratoryTest, bool>> filter, bool isArchived = false)
        {
            var laboratoryTest = await _unitOfWork.LaboratoryTest.GetLaboratoryTest(filter, isArchived);

            if (laboratoryTest == null)
            {
                return null;
            }

            laboratoryTest.TestResults = laboratoryTest.TestResults.OrderBy(r => r.RowNumber).ToList();
            return _mapper.Map<LaboratoryTestDto>(laboratoryTest);
        }

        public async Task<IEnumerable<LaboratoryTestDto>?> GetAll(Expression<Func<LaboratoryTest, bool>>? filter = null, bool isArchived = false)
        {
            var laboratoryTests = await _unitOfWork.LaboratoryTest.GetLaboratoryTests(filter, isArchived);

            if (laboratoryTests == null || !laboratoryTests.Any())
            {
                return null;
            }

            return _mapper.Map<IEnumerable<LaboratoryTestDto>>(laboratoryTests);
        }

        public async Task<int> GetLaboratoryTestsCount(Expression<Func<LaboratoryTest, bool>>? filter = null, bool isArchived = false)
        {
            return await _unitOfWork.LaboratoryTest.GetLaboratoryTestsCount(filter, isArchived);
        }
    }
}
