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
    public interface ITestPropertyCategoryService
    {
        Task<TestPropertyCategoryDto> Save(TestPropertyCategoryDto dto);
        Task<TestPropertyCategoryDto> Update(TestPropertyCategoryDto dto);
        Task<bool> Delete(int id);
        Task<IEnumerable<TestPropertyCategoryDto>?> GetAll(Expression<Func<TestPropertyCategory, bool>>? filter = null, string? includeProperties = null);
        Task<TestPropertyCategoryDto?> Get(Expression<Func<TestPropertyCategory, bool>> filter, string? includeProperties = null);
    }
}
