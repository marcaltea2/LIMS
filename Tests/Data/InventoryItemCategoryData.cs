using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tests.Data
{
    public static class InventoryItemCategoryData
    {
        public static List<InventoryItemCategory> GetCategories() => new()
    {
        new InventoryItemCategory { CategoryId = 1, CategoryName = "Chemicals" },
        new InventoryItemCategory { CategoryId = 2, CategoryName = "Glassware" },
        new InventoryItemCategory { CategoryId = 3, CategoryName = "Tools" }
    };
    }
}
