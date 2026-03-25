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

                // *** TECHNICAL ***
                new ProductType { ProductTypeId = 1, ProductTypeName = "Technical - Lubes", ProductTypeCode = "TL" },
                new ProductType { ProductTypeId = 2, ProductTypeName = "Technical - Fuel", ProductTypeCode = "TF" },

                new ProductType { ProductTypeId = 3, ProductTypeName = "Misc - Fuels", ProductTypeCode = "MF" },
                new ProductType { ProductTypeId = 4, ProductTypeName = "Misc - Lubes", ProductTypeCode = "ML" },
                new ProductType { ProductTypeId = 5, ProductTypeName = "Misc - Others", ProductTypeCode = "MO" },

                // *** FUELS ***
                new ProductType { ProductTypeId = 6, ProductTypeName = "Fuels - ADO", ProductTypeCode = "FA" },
                new ProductType { ProductTypeId = 7, ProductTypeName = "Fuels - Avgas", ProductTypeCode = "FA" },
                new ProductType { ProductTypeId = 8, ProductTypeName = "Fuels - CME", ProductTypeCode = "FC" },
                new ProductType { ProductTypeId = 9, ProductTypeName = "Fuels - Ethanol", ProductTypeCode = "FE" },
                new ProductType { ProductTypeId = 10, ProductTypeName = "Fuels - Fuel Additive", ProductTypeCode = "FFA" },
                new ProductType { ProductTypeId = 11, ProductTypeName = "Fuels - Gasoline", ProductTypeCode = "FG" },
                new ProductType { ProductTypeId = 12, ProductTypeName = "Fuels - Jet A-1", ProductTypeCode = "FJA" },
                new ProductType { ProductTypeId = 13, ProductTypeName = "Fuels - Kerosene", ProductTypeCode = "FK" },
                new ProductType { ProductTypeId = 14, ProductTypeName = "Fuels - LPG", ProductTypeCode = "FL" },

                // *** LUBES ***
                new ProductType { ProductTypeId = 15, ProductTypeName = "Lubes - AFA 5%", ProductTypeCode = "LA" },
                new ProductType { ProductTypeId = 16, ProductTypeName = "Lubes - Process Oil", ProductTypeCode = "LPO" },
                new ProductType { ProductTypeId = 17, ProductTypeName = "Lubes - Gear Oil", ProductTypeCode = "LGO" },
                new ProductType { ProductTypeId = 18, ProductTypeName = "Lubes - Hydraulic Oil", ProductTypeCode = "LHO" },
                new ProductType { ProductTypeId = 19, ProductTypeName = "Lubes - Industrial Oil", ProductTypeCode = "LIO" },
                new ProductType { ProductTypeId = 20, ProductTypeName = "Lubes - Marine Oil", ProductTypeCode = "LMO" },
                new ProductType { ProductTypeId = 21, ProductTypeName = "Lubes - Automotive Oil", ProductTypeCode = "LAO" },
                new ProductType { ProductTypeId = 22, ProductTypeName = "Lubes - Special", ProductTypeCode = "LS" },
                new ProductType { ProductTypeId = 23, ProductTypeName = "Lubes - Aftermarket", ProductTypeCode = "LA" },
                new ProductType { ProductTypeId = 24, ProductTypeName = "Lubes - Pbase", ProductTypeCode = "LP" },
                new ProductType { ProductTypeId = 25, ProductTypeName = "Lubes - Filling/Delivery", ProductTypeCode = "LFD" },
                new ProductType { ProductTypeId = 26, ProductTypeName = "Lubes - Miscellaneous", ProductTypeCode = "LM" },
                new ProductType { ProductTypeId = 27, ProductTypeName = "Lubes - Monitoring", ProductTypeCode = "LM" },
                new ProductType { ProductTypeId = 28, ProductTypeName = "Lubes - Incoming Baseoil", ProductTypeCode = "LIB" },
                new ProductType { ProductTypeId = 29, ProductTypeName = "Lubes - Incoming Additive", ProductTypeCode = "LIA" },
                new ProductType { ProductTypeId = 30, ProductTypeName = "Lubes - Opening/Closing Density", ProductTypeCode = "LOCD" },
                new ProductType { ProductTypeId = 31, ProductTypeName = "Lubes - Storage Baseoil", ProductTypeCode = "LSB" },
                new ProductType { ProductTypeId = 32, ProductTypeName = "Lubes - Storage Additive", ProductTypeCode = "LSA" },
                new ProductType { ProductTypeId = 33, ProductTypeName = "Lubes - Brakefluid", ProductTypeCode = "LB" }
            );
        }
    }
}
