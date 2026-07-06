using Common.Helpers.Models;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Interfaces
{
    public interface ILaboratoryTestRepository : IRepository<LaboratoryTest>
    {
        void SoftRemove(LaboratoryTest entity);

        Task<LaboratoryTest?> UpdateLabTest(LaboratoryTest entity);

        Task<bool> ReturnLabTest(int id, int userId, string userRole);

        Task<bool> CertifyLabTest(int id, int userId);
        Task<bool> ApproveLabTest(int id, int userId);
        Task<bool> OICApproveLabTest(int id, int userId);
        Task<bool> AssignOICLabTest(int oicApproverId, int id, int userId);
        Task<bool> ArchiveLabTest(int id, int userId);
        Task<bool> ArchiveLabTests(List<int> ids, int userId);
        Task<bool> UnarchiveLabTest(int id, int userId);
        Task<bool> UnarchiveLabTests(List<int> ids, int userId);
        Task<LaboratoryTest?> GetLaboratoryTest(int id, bool isArchived, bool includeUserImages);
        Task<ApproversImages> GetApproversImagesAsync(int id, bool isArchived);
        Task<DashboardCounts> GetDashboardCount(int? userId, int? clientId, string role);
        Task<string> GenerateLTRNumber(string locationCode, string productTypeCode);
    }
}
