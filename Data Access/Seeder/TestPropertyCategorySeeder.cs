using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data_Access.Seeder
{
    public static class TestPropertyCategorySeeder
    {
        public static void SeedTestPropertyCategory(ModelBuilder builder)
        {
            builder.Entity<TestPropertyCategory>().HasData(

                new TestPropertyCategory { TestPropertyCategoryId = 1, TestPropertyCategoryName = "Automotive Oil", ProductTypeId = 1 },
                new TestPropertyCategory { TestPropertyCategoryId = 2, TestPropertyCategoryName = "Gear Oil", ProductTypeId = 1 },
                new TestPropertyCategory { TestPropertyCategoryId = 3, TestPropertyCategoryName = "Hydraulic Oil", ProductTypeId = 1 },
                new TestPropertyCategory { TestPropertyCategoryId = 4, TestPropertyCategoryName = "Industrial Oil", ProductTypeId = 1 },
                new TestPropertyCategory { TestPropertyCategoryId = 5, TestPropertyCategoryName = "Marine Oil", ProductTypeId = 1 },
                new TestPropertyCategory { TestPropertyCategoryId = 6, TestPropertyCategoryName = "Specialty Products", ProductTypeId = 1 },
                new TestPropertyCategory { TestPropertyCategoryId = 7, TestPropertyCategoryName = "Industial Oil", ProductTypeId = 1 },
                new TestPropertyCategory { TestPropertyCategoryId = 8, TestPropertyCategoryName = "Process Oil", ProductTypeId = 1 },
                new TestPropertyCategory { TestPropertyCategoryId = 9, TestPropertyCategoryName = "After Market", ProductTypeId = 1 },
                new TestPropertyCategory { TestPropertyCategoryId = 10, TestPropertyCategoryName = "Pbase Product", ProductTypeId = 1 },
                new TestPropertyCategory { TestPropertyCategoryId = 11, TestPropertyCategoryName = "Asphalt Based", ProductTypeId = 1 }
            );
        }
    }
}
