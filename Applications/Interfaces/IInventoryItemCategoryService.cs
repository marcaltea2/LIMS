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
    public interface IInventoryItemCategoryService
    {
        Task<IEnumerable<InventoryItemCategoryDto>?> GetAll(Expression<Func<InventoryItemCategory, bool>>? filter = null);
        Task<List<InventoryCategorySummary>> GetCategorySummaries();
    }
}
