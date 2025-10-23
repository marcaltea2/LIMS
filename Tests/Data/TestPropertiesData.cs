using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit.Sdk;

namespace Tests.Data
{
    public static class TestPropertiesData
    {
        public static List<TestProperty> GetProperties() => new()
        {
            new TestProperty { TestPropertyId = 1, PropertyName = "Appearance", TestMethod = "Visual" },
            new TestProperty { TestPropertyId = 2, PropertyName = "Color, ASTM Color", TestMethod = "ASTM D1500" },
            new TestProperty { TestPropertyId = 3, PropertyName = "Density at 15°C, kg/L", TestMethod = "ASTM D1298 / ASTM D4052" },
            new TestProperty { TestPropertyId = 4, PropertyName = "Flash Point, PMCC, °C", TestMethod = "ASTM D93 Proc. A" }
        };
    }
}
