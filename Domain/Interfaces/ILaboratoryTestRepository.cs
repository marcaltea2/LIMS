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

        Task<bool> CertifyLabTest(int id, int userId);

        Task<bool> ApproveLabTest(int id, int userId);

        Task<bool> ArchiveLabTest(int id, int userId);

        Task<bool> ArchiveLabTests(List<int> ids, int userId);

        Task<LaboratoryTest?> GetLaboratoryTest(Expression<Func<LaboratoryTest, bool>> filter, bool isArchived = false);

        Task<IEnumerable<LaboratoryTest>> GetLaboratoryTests(Expression<Func<LaboratoryTest, bool>>? filter = null, bool isArchived = false);
        Task<int> GetLaboratoryTestsCount(Expression<Func<LaboratoryTest, bool>>? filter = null, bool isArchived = false);

        Task<string> GenerateLTRNumber();
    }
}
