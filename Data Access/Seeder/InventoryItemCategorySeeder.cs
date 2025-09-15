using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data_Access.Seeder
{
    public class InventoryItemCategorySeeder
    {
        public static void SeedInventoryItemCategories(ModelBuilder builder)
        {
            builder.Entity<InventoryItemCategory>().HasData(
                new InventoryItemCategory { CategoryId = 1, CategoryName = "Laboratory Reagents" },
                new InventoryItemCategory { CategoryId = 2, CategoryName = "Chemicals" },
                new InventoryItemCategory { CategoryId = 3, CategoryName = "Glasswares" },
                new InventoryItemCategory { CategoryId = 4, CategoryName = "Office Supplies" },
                new InventoryItemCategory { CategoryId = 5, CategoryName = "Equipment" }
            );
        }
    }
}
