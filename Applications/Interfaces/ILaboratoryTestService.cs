using Applications.DTOs;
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

        Task<LaboratoryTestDto?> Get(Expression<Func<LaboratoryTest, bool>> filter, bool isArchived = false);

        Task<IEnumerable<LaboratoryTestDto>?> GetAll(Expression<Func<LaboratoryTest, bool>>? filter = null, bool isArchived = false);

        Task<int> GetLaboratoryTestsCount(Expression<Func<LaboratoryTest, bool>>? filter = null, bool isArchived = false);
    }
}
