using Common.Constants;
using Data_Access.DbContext;
using Domain.Entities;
using Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data_Access.Repositories
{
    public class InventoryTransactionRepository : Repository<InventoryTransaction>, IInventoryTransactionRepository
    {
        private readonly ApplicationDbContext _db;
        public InventoryTransactionRepository(ApplicationDbContext db) : base(db)
        {
            _db = db;
        }

        public async Task<(InventoryTransaction, int LatestQuantity, bool IsCritical)> SaveTransaction(InventoryTransaction transaction)
        {
            await ValidateStock(transaction);

            _db.InventoryTransactions.Add(transaction);
            await _db.SaveChangesAsync();

            return await GetStockResult(transaction.ItemId, transaction);
        }

        public async Task<(InventoryTransaction Transaction, int LatestQuantity, bool IsCritical)> UpdateTransaction(InventoryTransaction transaction)
        {
            var existing = await _db.InventoryTransactions.FindAsync(transaction.TransactionId);
            if (existing == null)
                throw new InvalidOperationException("Transaction not found.");

            int currentStock = await GetItemStock(transaction.ItemId, excludeTransactionId: transaction.TransactionId);

            // Validate if Out transaction is valid
            if (transaction.TransactionType == TransactionType.Out &&
                transaction.Quantity > currentStock)
            {
                throw new InvalidOperationException("Not enough stock available after update.");
            }

            existing.ItemId = transaction.ItemId;
            existing.TransactionType = transaction.TransactionType;
            existing.Quantity = transaction.Quantity;
            existing.TransactionDate = transaction.TransactionDate;
            existing.LabLocationId = transaction.LabLocationId;
            existing.ModifiedById = transaction.ModifiedById;
            existing.ModifiedDate = DateTime.Now;

            await _db.SaveChangesAsync();

            return await GetStockResult(transaction.ItemId, existing);
        }

        public async Task<List<(int ItemId, string ItemName, int AvailableStock, int CriticalQuantity)>> GetAllItemStocks(int? categoryId = null)
        {
            var query = _db.InventoryItems
                        .Where(i => i.IsActive)
                        .AsQueryable();

            if (categoryId.HasValue)
            {
                query = query.Where(i => i.CategoryId == categoryId.Value);
            }

            return await query
                .Select(item => new
                {
                    item.ItemId,
                    item.Name,
                    item.CriticalLevel,
                    StockIn = item.InventoryTransactions
                        .Where(t => t.IsActive && t.TransactionType == TransactionType.In)
                        .Sum(t => (int?)t.Quantity) ?? 0,
                    StockOut = item.InventoryTransactions
                        .Where(t => t.IsActive && t.TransactionType == TransactionType.Out)
                        .Sum(t => (int?)t.Quantity) ?? 0
                })
                .Select(x => new ValueTuple<int, string, int, int>(
                    x.ItemId,
                    x.Name,
                    x.StockIn - x.StockOut,
                    x.CriticalLevel
                ))
                .ToListAsync();
        }

        public async Task<int> GetTotalStockCount()
        {
            var stockIn = await _db.InventoryTransactions
                .Where(t => t.IsActive && t.TransactionType == TransactionType.In)
                .SumAsync(t => (int?)t.Quantity) ?? 0;

            var stockOut = await _db.InventoryTransactions
                .Where(t => t.IsActive && t.TransactionType == TransactionType.Out)
                .SumAsync(t => (int?)t.Quantity) ?? 0;

            return stockIn - stockOut;
        }

        public void SoftRemove(InventoryTransaction entity)
        {
            entity.IsActive = false;
            _db.InventoryTransactions.Update(entity);
        }

        public async Task<List<(int ItemId, string ItemName, int AvailableStock, int CriticalQuantity)>> GetCriticalItemStocks()
        {
            var items = await _db.InventoryItems
                .Where(i => i.IsActive)
                .Select(item => new
                {
                    item.ItemId,
                    item.Name,
                    item.CriticalLevel,
                    StockIn = item.InventoryTransactions
                        .Where(t => t.IsActive && t.TransactionType == TransactionType.In)
                        .Sum(t => (int?)t.Quantity) ?? 0,
                    StockOut = item.InventoryTransactions
                        .Where(t => t.IsActive && t.TransactionType == TransactionType.Out)
                        .Sum(t => (int?)t.Quantity) ?? 0
                })
                .ToListAsync();

            return items
                .Select(x => (
                    x.ItemId,
                    x.Name,
                    x.StockIn - x.StockOut,
                    x.CriticalLevel
                ))
                .Where(x => x.Item3 <= x.Item4)
                .ToList();
        }

        public async Task<int> GetCriticalItemCount()
        {
            return await _db.InventoryItems
                .Select(item => new
                {
                    StockIn = item.InventoryTransactions
                        .Where(t => t.IsActive && t.TransactionType == TransactionType.In)
                        .Sum(t => (int?)t.Quantity) ?? 0,
                    StockOut = item.InventoryTransactions
                        .Where(t => t.IsActive && t.TransactionType == TransactionType.Out)
                        .Sum(t => (int?)t.Quantity) ?? 0,
                    item.CriticalLevel
                })
                .CountAsync(x => (x.StockIn - x.StockOut) <= x.CriticalLevel);
        }


        private async Task<int> GetItemStock(int itemId, int? excludeTransactionId = null)
        {
            var query = _db.InventoryTransactions
                .Where(t => t.ItemId == itemId && t.IsActive);

            if (excludeTransactionId.HasValue)
                query = query.Where(t => t.TransactionId != excludeTransactionId.Value);

            var stockIn = await query
                .Where(t => t.TransactionType == TransactionType.In)
                .SumAsync(t => (int?)t.Quantity) ?? 0;

            var stockOut = await query
                .Where(t => t.TransactionType == TransactionType.Out)
                .SumAsync(t => (int?)t.Quantity) ?? 0;

            return stockIn - stockOut;
        }

        private async Task ValidateStock(InventoryTransaction transaction, int? excludeTransactionId = null)
        {
            int currentStock = await GetItemStock(transaction.ItemId, excludeTransactionId);

            if (transaction.TransactionType == TransactionType.Out &&
                transaction.Quantity > currentStock)
            {
                string message = excludeTransactionId == null
                    ? "Not enough stock available to perform this transaction."
                    : "Not enough stock available after update.";

                throw new InvalidOperationException(message);
            }
        }

        private async Task<(InventoryTransaction Transaction, int LatestQuantity, bool IsCritical)> GetStockResult(int itemId, InventoryTransaction transaction)
        {
            int latestStock = await GetItemStock(itemId);

            var item = await _db.InventoryItems
                .AsNoTracking()
                .FirstOrDefaultAsync(i => i.ItemId == itemId);

            bool isCritical = item != null && latestStock <= item.CriticalLevel;

            return (transaction, latestStock, isCritical);
        }

    }
}
