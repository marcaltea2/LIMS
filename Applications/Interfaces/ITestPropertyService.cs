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
    public interface ITestPropertyService
    {
        Task<TestPropertyDto> Save(TestPropertyDto dto);
        Task<TestPropertyDto> Update(TestPropertyDto dto);
        Task<bool> Delete(int id);
        Task<IEnumerable<TestPropertyDto>?> GetAll(Expression<Func<TestProperty, bool>>? filter = null, string? includeProperties = null);
        Task<TestPropertyDto?> Get(Expression<Func<TestProperty, bool>> filter, string? includeProperties = null);
    }
}
