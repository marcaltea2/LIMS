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
                new TestPropertyMethod { TestPropertyMethodId = 2, TestPropertyMethodName = "ASTM D92" },
                new TestPropertyMethod { TestPropertyMethodId = 3, TestPropertyMethodName = "ASTM D445" },
                new TestPropertyMethod { TestPropertyMethodId = 4, TestPropertyMethodName = "ASTM D893" },
                new TestPropertyMethod { TestPropertyMethodId = 5, TestPropertyMethodName = "ASTM D2896" },
                new TestPropertyMethod { TestPropertyMethodId = 6, TestPropertyMethodName = "ASTM D95" },
                new TestPropertyMethod { TestPropertyMethodId = 7, TestPropertyMethodName = "ASTM D974" },
                new TestPropertyMethod { TestPropertyMethodId = 8, TestPropertyMethodName = "ASTM D1500" },
                new TestPropertyMethod { TestPropertyMethodId = 9, TestPropertyMethodName = "ASTM D1298" },
                new TestPropertyMethod { TestPropertyMethodId = 10, TestPropertyMethodName = "ASTM D2270" },
                new TestPropertyMethod { TestPropertyMethodId = 11, TestPropertyMethodName = "ASTM D5185" },
                new TestPropertyMethod { TestPropertyMethodId = 12, TestPropertyMethodName = "ASTM D4927" },
                new TestPropertyMethod { TestPropertyMethodId = 13, TestPropertyMethodName = "ASTM D6443" },
                new TestPropertyMethod { TestPropertyMethodId = 14, TestPropertyMethodName = "Crackle Test" }
            );
        }
    }
}
