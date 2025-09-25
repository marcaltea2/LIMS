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
                new ProductType { ProductTypeId = 1, ProductTypeName = "Fuels - Diesel" },
                new ProductType { ProductTypeId = 2, ProductTypeName = "Fuels - Gasoline" },
                new ProductType { ProductTypeId = 3, ProductTypeName = "Fuels - Kerosene" },
                new ProductType { ProductTypeId = 4, ProductTypeName = "Fuels - Jet A-1" },
                new ProductType { ProductTypeId = 5, ProductTypeName = "Fuels - Aviation Gasoline" },
                new ProductType { ProductTypeId = 6, ProductTypeName = "Fuels - Black Products" },
                new ProductType { ProductTypeId = 7, ProductTypeName = "Fuels - E10 Gasoline" },
                new ProductType { ProductTypeId = 8, ProductTypeName = "Fuels - Biodiesel" },
                new ProductType { ProductTypeId = 9, ProductTypeName = "Fuels - Bioethanol" },
                new ProductType { ProductTypeId = 10, ProductTypeName = "Lubricants" },
                new ProductType { ProductTypeId = 11, ProductTypeName = "Lubricants - Aftermarket Products" },
                new ProductType { ProductTypeId = 12, ProductTypeName = "Lubricants - Base Oils" },
                new ProductType { ProductTypeId = 13, ProductTypeName = "Lubricants - Insulating Oils" },
                new ProductType { ProductTypeId = 14, ProductTypeName = "Lubricants - Solvents" },
                new ProductType { ProductTypeId = 15, ProductTypeName = "Lubricant Additives" },
                new ProductType { ProductTypeId = 16, ProductTypeName = "Lubricant Additives - Refined Coco Oil" },
                new ProductType { ProductTypeId = 17, ProductTypeName = "Fuel Additives" },
                new ProductType { ProductTypeId = 18, ProductTypeName = "Fuel Dyes" },
                new ProductType { ProductTypeId = 19, ProductTypeName = "Grease" },
                new ProductType { ProductTypeId = 20, ProductTypeName = "Grease Additives" },
                new ProductType { ProductTypeId = 21, ProductTypeName = "Brake Fluid" },
                new ProductType { ProductTypeId = 22, ProductTypeName = "Asphalt" },
                new ProductType { ProductTypeId = 23, ProductTypeName = "LPG" },
                new ProductType { ProductTypeId = 24, ProductTypeName = "Process Oil" },
                new ProductType { ProductTypeId = 25, ProductTypeName = "Gear Oil" },
                new ProductType { ProductTypeId = 26, ProductTypeName = "Hydraulic Oil" },
                new ProductType { ProductTypeId = 27, ProductTypeName = "Industrial Oils" },
                new ProductType { ProductTypeId = 28, ProductTypeName = "Marine Oil" },
                new ProductType { ProductTypeId = 29, ProductTypeName = "Automotive Oil" },
                new ProductType { ProductTypeId = 30, ProductTypeName = "Specialty Products" },
                new ProductType { ProductTypeId = 31, ProductTypeName = "Pbase Product" },
                new ProductType { ProductTypeId = 32, ProductTypeName = "Asphalt-based" },
                new ProductType { ProductTypeId = 33, ProductTypeName = "PAAD" },
                new ProductType { ProductTypeId = 34, ProductTypeName = "PFAD" },
                new ProductType { ProductTypeId = 35, ProductTypeName = "PGAD" },
                new ProductType { ProductTypeId = 36, ProductTypeName = "PSAD" },
                new ProductType { ProductTypeId = 37, ProductTypeName = "PMAD" },
                new ProductType { ProductTypeId = 38, ProductTypeName = "PIAD" },
                new ProductType { ProductTypeId = 39, ProductTypeName = "PHAD" },
                new ProductType { ProductTypeId = 40, ProductTypeName = "PGRA" },
                new ProductType { ProductTypeId = 41, ProductTypeName = "PBAD" },
                new ProductType { ProductTypeId = 42, ProductTypeName = "JXTG" }
            );
        }
    }
}
