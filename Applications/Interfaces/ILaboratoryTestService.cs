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
        Task<LaboratoryTestDto> Save(LaboratoryTestDto dto, string labLocationCode);
        Task<LaboratoryTestDto> Update(LaboratoryTestDto dto);
        Task<bool> ReturnLabTest(int id, string remarks);
        Task<bool> CertifyLabTest(int id);
        Task<bool> ApproveLabTest(int id);
        Task<bool> OICApproveLabTest(int id);
        Task<bool> AssignOICLabTest(int oicApproverId, int id, string? remarks);
        Task<bool> ArchiveLabTest(int id);
        Task<bool> ArchiveLabTests(List<int> ids);
        Task<bool> UnarchiveLabTest(int id);
        Task<bool> UnarchiveLabTests(List<int> ids);
        Task<bool> Delete(int id);
        Task<LaboratoryTestDto?> Get(int id, bool isArchived = false, bool includeUserImages = false);
        Task<ApproversImagesDto> GetApproverImagesAsync(int id, bool isArchived = false);
        Task<DashboardCounts> GetDashboardCount(int? userId, int? clientId, string role);
        Task<ResultResponse> SendEmailLabTestCreated(LaboratoryTestDto labTest);
        Task<ResultResponse> SendEmailLabTestReturnedToTester(LaboratoryTestDto labTest);
        Task<ResultResponse> SendEmailLabTestReturnedToCertifier(LaboratoryTestDto labTest);
        Task<ResultResponse> SendEmailLabTestResubmit(LaboratoryTestDto labTest);
        Task<ResultResponse> SendEmailLabTestToCertify(LaboratoryTestDto labTest);
        Task<ResultResponse> SendEmailLabTestToOICApprove(LaboratoryTestDto labTest);
        Task<ResultResponse> SendEmailLabTestToApprove(LaboratoryTestDto labTest);
        Task<ResultResponse> SendEmailLabTestCertified(LaboratoryTestDto labTest);
        Task<ResultResponse> SendEmailLabTestApproved(LaboratoryTestDto labTest);
    }
}
