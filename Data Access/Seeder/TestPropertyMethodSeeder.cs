using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data_Access.Seeder
{
    public static class TestPropertyMethodSeeder
    {
        public static void SeedTestPropertyMethod(ModelBuilder builder)
        {
            builder.Entity<TestPropertyMethod>().HasData(

                new TestPropertyMethod { TestPropertyMethodId = 1, TestPropertyMethodName = "Visual" },
                new TestPropertyMethod { TestPropertyMethodId = 2, TestPropertyMethodName = "ASTM D1500" },
                new TestPropertyMethod { TestPropertyMethodId = 3, TestPropertyMethodName = "ASTM D1298" },
                new TestPropertyMethod { TestPropertyMethodId = 4, TestPropertyMethodName = "ASTM D4052" },
                new TestPropertyMethod { TestPropertyMethodId = 5, TestPropertyMethodName = "ASTM D93" },
                new TestPropertyMethod { TestPropertyMethodId = 6, TestPropertyMethodName = "ASTM D445" },
                new TestPropertyMethod { TestPropertyMethodId = 7, TestPropertyMethodName = "ASTM D2161" },
                new TestPropertyMethod { TestPropertyMethodId = 8, TestPropertyMethodName = "ASTM D2709" },
                new TestPropertyMethod { TestPropertyMethodId = 9, TestPropertyMethodName = "ASTM D2622" },
                new TestPropertyMethod { TestPropertyMethodId = 10, TestPropertyMethodName = "ASTM D5453" },
                new TestPropertyMethod { TestPropertyMethodId = 11, TestPropertyMethodName = "ASTM D6079" },
                new TestPropertyMethod { TestPropertyMethodId = 12, TestPropertyMethodName = "EN 14078" },
                new TestPropertyMethod { TestPropertyMethodId = 13, TestPropertyMethodName = "Calculated" },
                new TestPropertyMethod { TestPropertyMethodId = 14, TestPropertyMethodName = "ASTM D6304" },
                new TestPropertyMethod { TestPropertyMethodId = 15, TestPropertyMethodName = "ASTM E203" },
                new TestPropertyMethod { TestPropertyMethodId = 16, TestPropertyMethodName = "ASTM D4868" },
                new TestPropertyMethod { TestPropertyMethodId = 17, TestPropertyMethodName = "ASTM D130" },
                new TestPropertyMethod { TestPropertyMethodId = 18, TestPropertyMethodName = "ASTM D6890" },
                new TestPropertyMethod { TestPropertyMethodId = 19, TestPropertyMethodName = "ASTM D482" },
                new TestPropertyMethod { TestPropertyMethodId = 20, TestPropertyMethodName = "ASTM D2500" },
                new TestPropertyMethod { TestPropertyMethodId = 21, TestPropertyMethodName = "ASTM D97" },
                new TestPropertyMethod { TestPropertyMethodId = 22, TestPropertyMethodName = "ASTM D95" },
                new TestPropertyMethod { TestPropertyMethodId = 23, TestPropertyMethodName = "ASTM D7687" },
                new TestPropertyMethod { TestPropertyMethodId = 24, TestPropertyMethodName = "In-House" }

            );
        }
    }
}
