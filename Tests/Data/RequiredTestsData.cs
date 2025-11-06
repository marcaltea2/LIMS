using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tests.Data
{
    public static class RequiredTestsData
    {
        public static List<RequiredTest> GetRequiredTests() => new()
        {
            new RequiredTest
                {
                    TestId = 1,
                    TestName = "Density / API Gravity"
                },
                new RequiredTest
                {
                    TestId = 2,
                    TestName = "Viscosity"
                },
                new RequiredTest
                {
                    TestId = 3,
                    TestName = "Flash Point"
                },
                new RequiredTest
                {
                    TestId = 4,
                    TestName = "Pour Point / Cloud Point"
                },
                new RequiredTest
                {
                    TestId = 5,
                    TestName = "Distillation Range (boiling characteristics)"
                }
        };
    }
}
