using Applications.DTOs;
using Common.Helpers.Models;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Applications.Interfaces
{
    public interface ILaboratoryTestService
    {
        Task<LaboratoryTestDto> Save(LaboratoryTestDto dto);

        Task<LaboratoryTestDto> Update(LaboratoryTestDto dto);

        Task<bool> CertifyLabTest(int id);

        Task<bool> ApproveLabTest(int id);

        Task<bool> ArchiveLabTest(int id);

        Task<bool> ArchiveLabTests(List<int> ids);

        Task<bool> Delete(int id);

        Task<LaboratoryTestDto?> Get(int id, bool isArchived = false, bool includeUserImages = false);
        Task<LaboratoryTestDto?> GetApproverImagesAsync(int id, bool isArchived = false, bool includeUserImages = false);

        Task<DashboardCounts> GetDashboardCount(int? userId, int? clientId, string role);

        Task<ResultResponse> SendEmailLabTestCreated(LaboratoryTestDto labTest);

        Task<ResultResponse> SendEmailLabTestToCertify(LaboratoryTestDto labTest);
        Task<ResultResponse> SendEmailLabTestToApprove(LaboratoryTestDto labTest);
        Task<ResultResponse> SendEmailLabTestCertified(LaboratoryTestDto labTest);
        Task<ResultResponse> SendEmailLabTestApproved(LaboratoryTestDto labTest);
    }
}
