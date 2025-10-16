using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Interfaces
{
    public interface IInventoryTransactionRepository : IRepository<InventoryTransaction>
    {
        Task<(InventoryTransaction, int LatestQuantity, bool IsCritical)> SaveTransaction(InventoryTransaction transaction);
        Task<(InventoryTransaction Transaction, int LatestQuantity, bool IsCritical)> UpdateTransaction(InventoryTransaction transaction);
        Task<List<(int ItemId, string ItemName, int AvailableStock, int CriticalQuantity)>> GetAllItemStocks(int? categoryId = null);
        Task<int> GetTotalStockCount();
        void SoftRemove(InventoryTransaction entity);
        Task<List<(int ItemId, string ItemName, int AvailableStock, int CriticalQuantity)>> GetCriticalItemStocks();
        Task<int> GetCriticalItemCount();
    }
}
