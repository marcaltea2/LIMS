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
                new TestProperty { TestPropertyId = 1, TestPropertyName = "Appearance", TestPropertyCategoryId = 1, TestPropertyMethodId = 1 },
                new TestProperty { TestPropertyId = 2, TestPropertyName = "Color, ASTM Color", TestPropertyCategoryId = 1, TestPropertyMethodId = 2 },
                new TestProperty { TestPropertyId = 3, TestPropertyName = "Density at 15°C, kg/L", TestPropertyCategoryId = 1, TestPropertyMethodId = 3 },
                new TestProperty { TestPropertyId = 4, TestPropertyName = "Flash Point, PMCC, °C", TestPropertyCategoryId = 1, TestPropertyMethodId = 5 },
                new TestProperty { TestPropertyId = 5, TestPropertyName = "Kinematic Viscosity at 40°C, cSt.", TestPropertyCategoryId = 1, TestPropertyMethodId = 6 },
                new TestProperty { TestPropertyId = 6, TestPropertyName = "Kinematic Viscosity at 37.8°C, cSt.", TestPropertyCategoryId = 1, TestPropertyMethodId = 6 },
                new TestProperty { TestPropertyId = 7, TestPropertyName = "Viscosity at 100°F, SSU", TestPropertyCategoryId = 1, TestPropertyMethodId = 7 },
                new TestProperty { TestPropertyId = 8, TestPropertyName = "Sediments and Water", TestPropertyCategoryId = 1, TestPropertyMethodId = 8 },
                new TestProperty { TestPropertyId = 9, TestPropertyName = "Sulfur, ppm or wt. %", TestPropertyCategoryId = 1, TestPropertyMethodId = 9 },
                new TestProperty { TestPropertyId = 10, TestPropertyName = "Lubricity, HFRR", TestPropertyCategoryId = 1, TestPropertyMethodId = 11 },
                new TestProperty { TestPropertyId = 11, TestPropertyName = "FAME, %vol.", TestPropertyCategoryId = 1, TestPropertyMethodId = 12 },
                new TestProperty { TestPropertyId = 12, TestPropertyName = "Methyl Laurate, C12", TestPropertyCategoryId = 1, TestPropertyMethodId = 13 },
                new TestProperty { TestPropertyId = 13, TestPropertyName = "Moisture Content, %vol.", TestPropertyCategoryId = 1, TestPropertyMethodId = 14 },
                new TestProperty { TestPropertyId = 14, TestPropertyName = "Calorific Value", TestPropertyCategoryId = 1, TestPropertyMethodId = 16 },
                new TestProperty { TestPropertyId = 15, TestPropertyName = "Copper Corrosion at 50°C", TestPropertyCategoryId = 1, TestPropertyMethodId = 17 },
                new TestProperty { TestPropertyId = 16, TestPropertyName = "Derived Cetane Number", TestPropertyCategoryId = 1, TestPropertyMethodId = 18 },
                new TestProperty { TestPropertyId = 17, TestPropertyName = "Ash, % mass", TestPropertyCategoryId = 1, TestPropertyMethodId = 19 },
                new TestProperty { TestPropertyId = 18, TestPropertyName = "Cloud Point, °C", TestPropertyCategoryId = 1, TestPropertyMethodId = 20 },
                new TestProperty { TestPropertyId = 19, TestPropertyName = "Pour Point, °C", TestPropertyCategoryId = 1, TestPropertyMethodId = 21 },
                new TestProperty { TestPropertyId = 20, TestPropertyName = "Water By Distillation, %vol.", TestPropertyCategoryId = 1, TestPropertyMethodId = 22 },
                new TestProperty { TestPropertyId = 21, TestPropertyName = "Cellular Adenosine Triphosphate", TestPropertyCategoryId = 1, TestPropertyMethodId = 23 },
                new TestProperty { TestPropertyId = 22, TestPropertyName = "Flash Point at Room Temperature, °C", TestPropertyCategoryId = 1, TestPropertyMethodId = 24 },
                new TestProperty { TestPropertyId = 23, TestPropertyName = "Color", TestPropertyCategoryId = 1, TestPropertyMethodId = 1 },
                new TestProperty { TestPropertyId = 24, TestPropertyName = "Distillation, °C", TestPropertyCategoryId = 1, TestPropertyMethodId = 5 },
                new TestProperty { TestPropertyId = 25, TestPropertyName = "Vapor Pressure at 37.8°C, kPa", TestPropertyCategoryId = 1, TestPropertyMethodId = 5 },
                new TestProperty { TestPropertyId = 26, TestPropertyName = "Research Octane Number", TestPropertyCategoryId = 1, TestPropertyMethodId = 5 },
                new TestProperty { TestPropertyId = 27, TestPropertyName = "Motor Octane Number", TestPropertyCategoryId = 1, TestPropertyMethodId = 5 },
                new TestProperty { TestPropertyId = 28, TestPropertyName = "Existent Gum", TestPropertyCategoryId = 1, TestPropertyMethodId = 5 },
                new TestProperty { TestPropertyId = 29, TestPropertyName = "Electrical Conductivity, pS/m", TestPropertyCategoryId = 1, TestPropertyMethodId = 9 },
                new TestProperty { TestPropertyId = 30, TestPropertyName = "Freezing Point, °C", TestPropertyCategoryId = 1, TestPropertyMethodId = 5 },
                new TestProperty { TestPropertyId = 31, TestPropertyName = "Lead Content, ppm", TestPropertyCategoryId = 1, TestPropertyMethodId = 24 },
                new TestProperty { TestPropertyId = 32, TestPropertyName = "Water Reaction Interface Rating", TestPropertyCategoryId = 1, TestPropertyMethodId = 5 },
                new TestProperty { TestPropertyId = 33, TestPropertyName = "Sodium", TestPropertyCategoryId = 1, TestPropertyMethodId = 24 },
                new TestProperty { TestPropertyId = 34, TestPropertyName = "Vanadium", TestPropertyCategoryId = 1, TestPropertyMethodId = 24 },
                new TestProperty { TestPropertyId = 35, TestPropertyName = "Ethanol, %vol.", TestPropertyCategoryId = 1, TestPropertyMethodId = 24 },
                new TestProperty { TestPropertyId = 36, TestPropertyName = "Methanol, %vol.", TestPropertyCategoryId = 1, TestPropertyMethodId = 24 },
                new TestProperty { TestPropertyId = 37, TestPropertyName = "Oxygenates, %vol.", TestPropertyCategoryId = 1, TestPropertyMethodId = 5 },
                new TestProperty { TestPropertyId = 38, TestPropertyName = "Total Acid Number, mg KOH/g", TestPropertyCategoryId = 1, TestPropertyMethodId = 5 },
                new TestProperty { TestPropertyId = 39, TestPropertyName = "Microcarbon Residue Test", TestPropertyCategoryId = 1, TestPropertyMethodId = 5 },
                new TestProperty { TestPropertyId = 40, TestPropertyName = "Oxidation Stability at 110°C", TestPropertyCategoryId = 1, TestPropertyMethodId = 12 }
          );
        }
    }
}
