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
            new TestPropertyCategory { TestPropertyCategoryId = 1, TestPropertyCategoryName = "Automotive Typical", ProductTypeId = 10 },
            new TestPropertyCategory { TestPropertyCategoryId = 2, TestPropertyCategoryName = "Hydraulic Typical", ProductTypeId = 10 },
            new TestPropertyCategory { TestPropertyCategoryId = 3, TestPropertyCategoryName = "Industrial Typical", ProductTypeId = 10 }
             );
        }
    }
}
