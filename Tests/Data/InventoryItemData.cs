using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tests.Data
{
    public static class InventoryItemData
    {
        public static List<InventoryItem> GetItems() => new()
        {
            new InventoryItem { ItemId = 1, Name = "Acetone", CategoryId = 1, CriticalLevel = 10, IsActive = true },
            new InventoryItem { ItemId = 2, Name = "Beaker 500ml", CategoryId = 2, CriticalLevel = 5, IsActive = true },
            new InventoryItem { ItemId = 3, Name = "Wrench", CategoryId = 3, CriticalLevel = 2, IsActive = false }
        };
    }
}
