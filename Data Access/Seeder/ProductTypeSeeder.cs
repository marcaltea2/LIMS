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
                new ProductType { ProductTypeId = 1, ProductTypeName = "Fuels - Diesel", ProductTypeCode = "FD" },
                new ProductType { ProductTypeId = 2, ProductTypeName = "Fuels - Gasoline", ProductTypeCode = "FG" },
                new ProductType { ProductTypeId = 3, ProductTypeName = "Fuels - Kerosene", ProductTypeCode = "FK" },
                new ProductType { ProductTypeId = 4, ProductTypeName = "Fuels - Jet A-1", ProductTypeCode = "FJA" },
                new ProductType { ProductTypeId = 5, ProductTypeName = "Fuels - Aviation Gasoline", ProductTypeCode = "FAG" },
                new ProductType { ProductTypeId = 6, ProductTypeName = "Fuels - Black Products", ProductTypeCode = "FBP" },
                new ProductType { ProductTypeId = 7, ProductTypeName = "Fuels - E10 Gasoline", ProductTypeCode = "FEG" },
                new ProductType { ProductTypeId = 8, ProductTypeName = "Fuels - Biodiesel", ProductTypeCode = "FB" },
                new ProductType { ProductTypeId = 9, ProductTypeName = "Fuels - Bioethanol", ProductTypeCode = "FBE" },
                new ProductType { ProductTypeId = 10, ProductTypeName = "Lubricants", ProductTypeCode = "L" },
                new ProductType { ProductTypeId = 11, ProductTypeName = "Lubricants - Aftermarket Products", ProductTypeCode = "LAP" },
                new ProductType { ProductTypeId = 12, ProductTypeName = "Lubricants - Base Oils", ProductTypeCode = "LBO" },
                new ProductType { ProductTypeId = 13, ProductTypeName = "Lubricants - Insulating Oils", ProductTypeCode = "LIO" },
                new ProductType { ProductTypeId = 14, ProductTypeName = "Lubricants - Solvents", ProductTypeCode = "LS" },
                new ProductType { ProductTypeId = 15, ProductTypeName = "Lubricant Additives", ProductTypeCode = "LA" },
                new ProductType { ProductTypeId = 16, ProductTypeName = "Lubricant Additives - Refined Coco Oil", ProductTypeCode = "LARCO" },
                new ProductType { ProductTypeId = 17, ProductTypeName = "Fuel Additives", ProductTypeCode = "FA" },
                new ProductType { ProductTypeId = 18, ProductTypeName = "Fuel Dyes", ProductTypeCode = "FD" },
                new ProductType { ProductTypeId = 19, ProductTypeName = "Grease", ProductTypeCode = "G" },
                new ProductType { ProductTypeId = 20, ProductTypeName = "Grease Additives", ProductTypeCode = "GA" },
                new ProductType { ProductTypeId = 21, ProductTypeName = "Brake Fluid", ProductTypeCode = "BF" },
                new ProductType { ProductTypeId = 22, ProductTypeName = "Asphalt", ProductTypeCode = "A" },
                new ProductType { ProductTypeId = 23, ProductTypeName = "LPG", ProductTypeCode = "LPG" },
                new ProductType { ProductTypeId = 24, ProductTypeName = "Process Oil", ProductTypeCode = "PO" },
                new ProductType { ProductTypeId = 25, ProductTypeName = "Gear Oil", ProductTypeCode = "GO" },
                new ProductType { ProductTypeId = 26, ProductTypeName = "Hydraulic Oil", ProductTypeCode = "HO" },
                new ProductType { ProductTypeId = 27, ProductTypeName = "Industrial Oils", ProductTypeCode = "IO" },
                new ProductType { ProductTypeId = 28, ProductTypeName = "Marine Oil", ProductTypeCode = "MO" },
                new ProductType { ProductTypeId = 29, ProductTypeName = "Automotive Oil", ProductTypeCode = "AO" },
                new ProductType { ProductTypeId = 30, ProductTypeName = "Specialty Products", ProductTypeCode = "SP" },
                new ProductType { ProductTypeId = 31, ProductTypeName = "Pbase Product", ProductTypeCode = "PP" },
                new ProductType { ProductTypeId = 32, ProductTypeName = "Asphalt-based", ProductTypeCode = "AB" },
                new ProductType { ProductTypeId = 33, ProductTypeName = "PAAD", ProductTypeCode = "PAAD" },
                new ProductType { ProductTypeId = 34, ProductTypeName = "PFAD", ProductTypeCode = "PFAD" },
                new ProductType { ProductTypeId = 35, ProductTypeName = "PGAD", ProductTypeCode = "PGAD" },
                new ProductType { ProductTypeId = 36, ProductTypeName = "PSAD", ProductTypeCode = "PSAD" },
                new ProductType { ProductTypeId = 37, ProductTypeName = "PMAD", ProductTypeCode = "PMAD" },
                new ProductType { ProductTypeId = 38, ProductTypeName = "PIAD", ProductTypeCode = "PIAD" },
                new ProductType { ProductTypeId = 39, ProductTypeName = "PHAD", ProductTypeCode = "PHAD" },
                new ProductType { ProductTypeId = 40, ProductTypeName = "PGRA", ProductTypeCode = "PGRA" },
                new ProductType { ProductTypeId = 41, ProductTypeName = "PBAD", ProductTypeCode = "PBAD" },
                new ProductType { ProductTypeId = 42, ProductTypeName = "JXTG", ProductTypeCode = "JXTG" }
            );
        }
    }
}
