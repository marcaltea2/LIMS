using Common.Constants;
using Common.Helpers.Models;
using Data_Access.DbContext;
using Domain.Entities;
using Domain.Interfaces;
using iText.Commons.Actions.Contexts;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data_Access.Repositories
{
    public class InventoryItemCategoryRepository : Repository<InventoryItemCategory>, IInventoryItemCategoryRepository
    {
        private readonly ApplicationDbContext _db;

        public InventoryItemCategoryRepository(ApplicationDbContext db) : base(db)
        {
            _db = db;
        }

        public async Task<List<InventoryCategorySummary>> GetCategorySummaries()
        {
            // Step 1: compute stock per item safely
            var itemsWithStock = await _db.InventoryItems
                .Where(i => i.IsActive)
                .Select(i => new
                {
                    i.CategoryId,
                    CategoryName = i.InventoryItemCategory.CategoryName,
                    Stock = i.InventoryTransactions
                        .Where(t => t.TransactionType == TransactionType.In)
                        .Sum(t => (int?)t.Quantity)    // nullable prevents errors if empty
                        -
                        i.InventoryTransactions
                        .Where(t => t.TransactionType == TransactionType.Out)
                        .Sum(t => (int?)t.Quantity) ?? 0,
                    i.CriticalLevel
                })
                .ToListAsync();

            // Step 2: group in memory
            var summaries = itemsWithStock
                .GroupBy(i => new { i.CategoryId, i.CategoryName })
                .Select(g => new InventoryCategorySummary
                {
                    CategoryId = g.Key.CategoryId,
                    CategoryName = g.Key.CategoryName,
                    TotalItems = g.Count(),
                    CriticalItems = g.Count(i => i.Stock <= i.CriticalLevel)
                })
                .ToList();

            return summaries;
        }
    }
}
