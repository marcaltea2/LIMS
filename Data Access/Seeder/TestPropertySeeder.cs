using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace Data_Access.Seeder
{
    public static class TestPropertySeeder
    {
        public static void SeedTestProperty(ModelBuilder builder)
        {
            builder.Entity<TestProperty>().HasData(
                // Automotive Oil (CategoryId = 1)
                new TestProperty { TestPropertyId = 1, TestPropertyName = "Flash Point, COC, °C", TestPropertyCategoryId = 1, TestPropertyMethodId = 2 },
                new TestProperty { TestPropertyId = 2, TestPropertyName = "Kinematic Viscosity at 40°C, cSt.", TestPropertyCategoryId = 1, TestPropertyMethodId = 3 },
                new TestProperty { TestPropertyId = 3, TestPropertyName = "Pentane Insolubles, %wt.", TestPropertyCategoryId = 1, TestPropertyMethodId = 4 },
                new TestProperty { TestPropertyId = 4, TestPropertyName = "Total Base Number, mg KOH/g", TestPropertyCategoryId = 1, TestPropertyMethodId = 5 },
                new TestProperty { TestPropertyId = 5, TestPropertyName = "Water by Distillation, %vol.", TestPropertyCategoryId = 1, TestPropertyMethodId = 6 },

                // Gear Oil (CategoryId = 2)
                new TestProperty { TestPropertyId = 6, TestPropertyName = "Flash Point, COC, °C", TestPropertyCategoryId = 2, TestPropertyMethodId = 2 },
                new TestProperty { TestPropertyId = 7, TestPropertyName = "Kinematic Viscosity at 40°C, cSt.", TestPropertyCategoryId = 2, TestPropertyMethodId = 3 },
                new TestProperty { TestPropertyId = 8, TestPropertyName = "Pentane Insolubles, %wt.", TestPropertyCategoryId = 2, TestPropertyMethodId = 4 },
                new TestProperty { TestPropertyId = 9, TestPropertyName = "Total Base Number, mg KOH/g", TestPropertyCategoryId = 2, TestPropertyMethodId = 5 },
                new TestProperty { TestPropertyId = 10, TestPropertyName = "Water by Distillation, %vol.", TestPropertyCategoryId = 2, TestPropertyMethodId = 6 },

                // Hydraulic Oil (CategoryId = 3)
                new TestProperty { TestPropertyId = 11, TestPropertyName = "Acid Number, mg KOH/g", TestPropertyCategoryId = 3, TestPropertyMethodId = 7 },
                new TestProperty { TestPropertyId = 12, TestPropertyName = "Kinematic Viscosity at 40°C, cSt.", TestPropertyCategoryId = 3, TestPropertyMethodId = 3 },
                new TestProperty { TestPropertyId = 13, TestPropertyName = "Pentane Insolubles, %wt.", TestPropertyCategoryId = 3, TestPropertyMethodId = 4 },
                new TestProperty { TestPropertyId = 14, TestPropertyName = "Water by Distillation, %vol.", TestPropertyCategoryId = 3, TestPropertyMethodId = 6 },

                // Industrial Oil (CategoryId = 4)
                new TestProperty { TestPropertyId = 15, TestPropertyName = "Kinematic Viscosity at 40°C, cSt.", TestPropertyCategoryId = 4, TestPropertyMethodId = 3 },
                new TestProperty { TestPropertyId = 16, TestPropertyName = "Pentane Insolubles, %wt.", TestPropertyCategoryId = 4, TestPropertyMethodId = 4 },
                new TestProperty { TestPropertyId = 17, TestPropertyName = "Total Base Number, mg KOH/g", TestPropertyCategoryId = 4, TestPropertyMethodId = 5 },
                new TestProperty { TestPropertyId = 18, TestPropertyName = "Water by Distillation, %vol.", TestPropertyCategoryId = 4, TestPropertyMethodId = 6 },

                // Marine Oil (CategoryId = 5)
                new TestProperty { TestPropertyId = 19, TestPropertyName = "Flash Point, COC, °C", TestPropertyCategoryId = 5, TestPropertyMethodId = 2 },
                new TestProperty { TestPropertyId = 20, TestPropertyName = "Kinematic Viscosity at 40°C, cSt.", TestPropertyCategoryId = 5, TestPropertyMethodId = 3 },
                new TestProperty { TestPropertyId = 21, TestPropertyName = "Pentane Insolubles, %wt.", TestPropertyCategoryId = 5, TestPropertyMethodId = 4 },
                new TestProperty { TestPropertyId = 22, TestPropertyName = "Total Base Number, mg KOH/g", TestPropertyCategoryId = 5, TestPropertyMethodId = 5 },
                new TestProperty { TestPropertyId = 23, TestPropertyName = "Water by Distillation, %vol.", TestPropertyCategoryId = 5, TestPropertyMethodId = 6 },

                // Specialty Products (CategoryId = 6)
                new TestProperty { TestPropertyId = 24, TestPropertyName = "Appearance", TestPropertyCategoryId = 6, TestPropertyMethodId = 1 },
                new TestProperty { TestPropertyId = 25, TestPropertyName = "Color, ASTM Color", TestPropertyCategoryId = 6, TestPropertyMethodId = 8 },
                new TestProperty { TestPropertyId = 26, TestPropertyName = "Density at 15°C, kg/L", TestPropertyCategoryId = 6, TestPropertyMethodId = 9 },
                new TestProperty { TestPropertyId = 27, TestPropertyName = "Kinematic Viscosity at 40°C, cSt.", TestPropertyCategoryId = 6, TestPropertyMethodId = 3 },
                new TestProperty { TestPropertyId = 28, TestPropertyName = "Kinematic Viscosity at 100°C, cSt.", TestPropertyCategoryId = 6, TestPropertyMethodId = 3 },
                new TestProperty { TestPropertyId = 29, TestPropertyName = "Viscosity Index", TestPropertyCategoryId = 6, TestPropertyMethodId = 10 },
                new TestProperty { TestPropertyId = 30, TestPropertyName = "Zinc, ppm", TestPropertyCategoryId = 6, TestPropertyMethodId = 11 },
                new TestProperty { TestPropertyId = 31, TestPropertyName = "Zinc, mass %", TestPropertyCategoryId = 6, TestPropertyMethodId = 12 },
                new TestProperty { TestPropertyId = 32, TestPropertyName = "Zinc, mass %", TestPropertyCategoryId = 6, TestPropertyMethodId = 13 },
                new TestProperty { TestPropertyId = 33, TestPropertyName = "Sediments", TestPropertyCategoryId = 6, TestPropertyMethodId = 1 },
                new TestProperty { TestPropertyId = 34, TestPropertyName = "Free Water", TestPropertyCategoryId = 6, TestPropertyMethodId = 14 }
          );
        }
    }
}
