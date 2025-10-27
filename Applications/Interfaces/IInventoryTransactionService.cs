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
    public interface IInventoryTransactionService
    {
        Task<(InventoryTransactionDto transaction, int LatestQuantity, bool IsCritical)> Save(InventoryTransactionDto dto);
        Task<(InventoryTransactionDto transaction, int LatestQuantity, bool IsCritical)> Update(InventoryTransactionDto dto);
        Task<bool> Delete(int id);
        Task<InventoryTransactionDto?> Get(Expression<Func<InventoryTransaction, bool>> filter, string? includeProperties = null);
        Task<IEnumerable<InventoryTransactionDto>?> GetAll(Expression<Func<InventoryTransaction, bool>>? filter = null, string? includeProperties = null);
        Task<List<ItemStock>?> GetAllItemStocks(int? categoryId = null);
        Task<int> GetTotalStockCount();
        Task<List<ItemStock>?> GetCriticalItemStocks();
        Task<int> GetCriticalItemCount();
        Task<ResultResponse> SendEmailInventoryCrticialLevel(InventoryItemDto item, int qty);
    }
}
