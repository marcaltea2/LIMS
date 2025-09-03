using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data_Access.Seeder
{
    public static class ProductTypeSeeder
    {
        public static void SeedProductTypes(ModelBuilder builder)
        {
            builder.Entity<ProductType>().HasData(
                new ProductType { ProductTypeId = 1, ProductTypeName = "Oil" },
                new ProductType { ProductTypeId = 2, ProductTypeName = "Gas" },
                new ProductType { ProductTypeId = 3, ProductTypeName = "Lubricants" },
                new ProductType { ProductTypeId = 4, ProductTypeName = "Asphalt" },
                new ProductType { ProductTypeId = 5, ProductTypeName = "Specialty Products" }
            );
        }
    }
}
