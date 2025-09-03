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
    public interface IProductService
    {
        Task<ProductDto> Save(ProductDto dto);

        Task<ProductDto> Update(ProductDto dto);

        Task<bool> Delete(int id);

        Task<ProductDto?> Get(Expression<Func<Product, bool>> filter, string? includeProperties = null);

        Task<IEnumerable<ProductDto>?> GetAll(Expression<Func<Product, bool>>? filter = null, string? includeProperties = null);
    }
}
