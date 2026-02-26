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
    public interface IProductTypeService
    {
        Task<ProductTypeDto> Save(ProductTypeDto dto);
        Task<ProductTypeDto> Update(ProductTypeDto dto);
        Task<bool> Delete(int id);
        Task<IEnumerable<ProductTypeDto>?> GetAll(Expression<Func<ProductType, bool>>? filter = null);
        Task<ProductTypeDto?> Get(Expression<Func<ProductType, bool>> filter, string? includeProperties = null);
    }
}
