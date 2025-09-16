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
        private readonly IAuditLogService _auditLogService;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public LaboratoryTestService(IUnitOfWork unitOfWork, IMapper mapper, IAuditLogService auditLogService, IHttpContextAccessor httpContextAccessor)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _auditLogService = auditLogService;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<LaboratoryTestDto> Save(LaboratoryTestDto dto)
        {
            var laboratoryTest = _mapper.Map<LaboratoryTest>(dto);

            laboratoryTest.LTRNumber = await _unitOfWork.LaboratoryTest.GenerateLTRNumber();
            laboratoryTest.Sample = null;
            laboratoryTest.TestedById = int.Parse(_httpContextAccessor.HttpContext?.User.GetUserId() ?? "0");
            laboratoryTest.CreatedBy = int.Parse(_httpContextAccessor.HttpContext?.User.GetUserId() ?? "0");
            laboratoryTest.CreatedDate = DateTime.UtcNow;

            await _unitOfWork.Sample.UpdateStatus(laboratoryTest.SampleId, 2); // Tested
            _unitOfWork.LaboratoryTest.Add(laboratoryTest);
            await _unitOfWork.Save();

            await _auditLogService.SaveLog(new LogDto
            {
                Action = "Laboratory Test Save",
                Remarks = $"Laboratory Test has been created."
            });

            return _mapper.Map<LaboratoryTestDto>(laboratoryTest);
        }

        public async Task<LaboratoryTestDto> Update(LaboratoryTestDto dto)
        {
            var laboratoryTest = _mapper.Map<LaboratoryTest>(dto);

            laboratoryTest.ModifiedBy = int.Parse(_httpContextAccessor.HttpContext?.User.GetUserId() ?? "0");
            laboratoryTest.ModifiedDate = DateTime.UtcNow;

            laboratoryTest = await _unitOfWork.LaboratoryTest.UpdateLabTest(laboratoryTest);
            await _unitOfWork.Save();

            await _auditLogService.SaveLog(new LogDto
            {
                Action = "Laboratory Test Update",
                Remarks = $"Laboratory Test has been updated."
            });

            return _mapper.Map<LaboratoryTestDto>(laboratoryTest);
        }

        public async Task<bool> CertifyLabTest(int id)
        {
            var userId = int.Parse(_httpContextAccessor.HttpContext?.User.GetUserId() ?? "0");

           var result = await _unitOfWork.LaboratoryTest.CertifyLabTest(id, userId);

            if (result)
            {
                await _unitOfWork.Save();

                await _auditLogService.SaveLog(new LogDto
                {
                    Action = "Certify Laboratory Test",
                    Remarks = $"Laboratory Test has been certified."
                });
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

                await _auditLogService.SaveLog(new LogDto
                {
                    Action = "Approve Laboratory Test",
                    Remarks = $"Laboratory Test has been approved."
                });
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

                await _auditLogService.SaveLog(new LogDto
                {
                    Action = "Archive Laboratory Test",
                    Remarks = $"Laboratory Test has been archived."
                });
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

                await _auditLogService.SaveLog(new LogDto
                {
                    Action = "Archive Group of Laboratory Test",
                    Remarks = $"Group of Laboratory Test has been archived."
                });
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

            await _auditLogService.SaveLog(new LogDto
            {
                Action = "Laboratory Test Delete",
                Remarks = $"Laboratory Test has been deleted."
            });

            return true;
        }

        public async Task<LaboratoryTestDto?> Get(Expression<Func<LaboratoryTest, bool>> filter)
        {
            var laboratoryTest = await _unitOfWork.LaboratoryTest.GetLaboratoryTest(filter);

            if (laboratoryTest == null)
            {
                return null;
            }

            laboratoryTest.TestResults = laboratoryTest.TestResults.OrderBy(r => r.RowNumber).ToList();
            return _mapper.Map<LaboratoryTestDto>(laboratoryTest);
        }

        public async Task<IEnumerable<LaboratoryTestDto>?> GetAll(Expression<Func<LaboratoryTest, bool>>? filter = null)
        {
            var laboratoryTests = await _unitOfWork.LaboratoryTest.GetLaboratoryTests(filter);

            if (laboratoryTests == null || !laboratoryTests.Any())
            {
                return null;
            }

            return _mapper.Map<IEnumerable<LaboratoryTestDto>>(laboratoryTests);
        }
    }
}
