using Common.Helpers.Models;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Interfaces
{
    public interface IInventoryItemCategoryRepository :  IRepository<InventoryItemCategory>
    {
        Task<List<InventoryCategorySummary>> GetCategorySummaries();
    }
}
