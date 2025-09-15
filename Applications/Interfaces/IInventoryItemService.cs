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
    public interface IInventoryItemService
    {
        Task<InventoryItemDto> Save(InventoryItemDto dto);

        Task<InventoryItemDto> Update(InventoryItemDto dto);

        Task<bool> Delete(int id);

        Task<InventoryItemDto?> Get(Expression<Func<InventoryItem, bool>> filter, string? includeProperties = null);

        Task<IEnumerable<InventoryItemDto>?> GetAll(Expression<Func<InventoryItem, bool>>? filter = null, string? includeProperties = null);
    }
}
