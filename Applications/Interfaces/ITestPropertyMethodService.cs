using Applications.DTOs;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using static Domain.Constants.Permissions;

namespace Applications.Interfaces
{
    public interface ITestPropertyMethodService
    {
        Task<TestPropertyMethodDto> Save(TestPropertyMethodDto dto);
        Task<TestPropertyMethodDto> Update(TestPropertyMethodDto dto);
        Task<bool> Delete(int id);
        Task<IEnumerable<TestPropertyMethodDto>?> GetAll(Expression<Func<TestPropertyMethod, bool>>? filter = null, string? includeProperties = null);
        Task<TestPropertyMethodDto?> Get(Expression<Func<TestPropertyMethod, bool>> filter, string? includeProperties = null);
    }
}
