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
                new TestProperty { TestPropertyId = 1, PropertyName = "Appearance", TestPropertyCategoryId = 1, TestPropertyMethodId = 1 },
                new TestProperty { TestPropertyId = 2, PropertyName = "Color, ASTM Color", TestPropertyCategoryId = 1, TestPropertyMethodId = 2 },
                new TestProperty { TestPropertyId = 3, PropertyName = "Density at 15°C, kg/L", TestPropertyCategoryId = 1, TestPropertyMethodId = 3 },
                new TestProperty { TestPropertyId = 4, PropertyName = "Flash Point, PMCC, °C", TestPropertyCategoryId = 1, TestPropertyMethodId = 5 },
                new TestProperty { TestPropertyId = 5, PropertyName = "Kinematic Viscosity at 40°C, cSt.", TestPropertyCategoryId = 1, TestPropertyMethodId = 6 },
                new TestProperty { TestPropertyId = 6, PropertyName = "Kinematic Viscosity at 37.8°C, cSt.", TestPropertyCategoryId = 1, TestPropertyMethodId = 6 },
                new TestProperty { TestPropertyId = 7, PropertyName = "Viscosity at 100°F, SSU", TestPropertyCategoryId = 1, TestPropertyMethodId = 7 },
                new TestProperty { TestPropertyId = 8, PropertyName = "Sediments and Water", TestPropertyCategoryId = 1, TestPropertyMethodId = 8 },
                new TestProperty { TestPropertyId = 9, PropertyName = "Sulfur, ppm or wt. %", TestPropertyCategoryId = 1, TestPropertyMethodId = 9 },
                new TestProperty { TestPropertyId = 10, PropertyName = "Lubricity, HFRR", TestPropertyCategoryId = 1, TestPropertyMethodId = 11 },
                new TestProperty { TestPropertyId = 11, PropertyName = "FAME, %vol.", TestPropertyCategoryId = 1, TestPropertyMethodId = 12 },
                new TestProperty { TestPropertyId = 12, PropertyName = "Methyl Laurate, C12", TestPropertyCategoryId = 1, TestPropertyMethodId = 13 },
                new TestProperty { TestPropertyId = 13, PropertyName = "Moisture Content, %vol.", TestPropertyCategoryId = 1, TestPropertyMethodId = 14 },
                new TestProperty { TestPropertyId = 14, PropertyName = "Calorific Value", TestPropertyCategoryId = 1, TestPropertyMethodId = 16 },
                new TestProperty { TestPropertyId = 15, PropertyName = "Copper Corrosion at 50°C", TestPropertyCategoryId = 1, TestPropertyMethodId = 17 },
                new TestProperty { TestPropertyId = 16, PropertyName = "Derived Cetane Number", TestPropertyCategoryId = 1, TestPropertyMethodId = 18 },
                new TestProperty { TestPropertyId = 17, PropertyName = "Ash, % mass", TestPropertyCategoryId = 1, TestPropertyMethodId = 19 },
                new TestProperty { TestPropertyId = 18, PropertyName = "Cloud Point, °C", TestPropertyCategoryId = 1, TestPropertyMethodId = 20 },
                new TestProperty { TestPropertyId = 19, PropertyName = "Pour Point, °C", TestPropertyCategoryId = 1, TestPropertyMethodId = 21 },
                new TestProperty { TestPropertyId = 20, PropertyName = "Water By Distillation, %vol.", TestPropertyCategoryId = 1, TestPropertyMethodId = 22 },
                new TestProperty { TestPropertyId = 21, PropertyName = "Cellular Adenosine Triphosphate", TestPropertyCategoryId = 1, TestPropertyMethodId = 23 },
                new TestProperty { TestPropertyId = 22, PropertyName = "Flash Point at Room Temperature, °C", TestPropertyCategoryId = 1, TestPropertyMethodId = 24 },
                new TestProperty { TestPropertyId = 23, PropertyName = "Color", TestPropertyCategoryId = 1, TestPropertyMethodId = 1 },
                new TestProperty { TestPropertyId = 24, PropertyName = "Distillation, °C", TestPropertyCategoryId = 1, TestPropertyMethodId = 5 },
                new TestProperty { TestPropertyId = 25, PropertyName = "Vapor Pressure at 37.8°C, kPa", TestPropertyCategoryId = 1, TestPropertyMethodId = 5 },
                new TestProperty { TestPropertyId = 26, PropertyName = "Research Octane Number", TestPropertyCategoryId = 1, TestPropertyMethodId = 5 },
                new TestProperty { TestPropertyId = 27, PropertyName = "Motor Octane Number", TestPropertyCategoryId = 1, TestPropertyMethodId = 5 },
                new TestProperty { TestPropertyId = 28, PropertyName = "Existent Gum", TestPropertyCategoryId = 1, TestPropertyMethodId = 5 },
                new TestProperty { TestPropertyId = 29, PropertyName = "Electrical Conductivity, pS/m", TestPropertyCategoryId = 1, TestPropertyMethodId = 9 },
                new TestProperty { TestPropertyId = 30, PropertyName = "Freezing Point, °C", TestPropertyCategoryId = 1, TestPropertyMethodId = 5 },
                new TestProperty { TestPropertyId = 31, PropertyName = "Lead Content, ppm", TestPropertyCategoryId = 1, TestPropertyMethodId = 24 },
                new TestProperty { TestPropertyId = 32, PropertyName = "Water Reaction Interface Rating", TestPropertyCategoryId = 1, TestPropertyMethodId = 5 },
                new TestProperty { TestPropertyId = 33, PropertyName = "Sodium", TestPropertyCategoryId = 1, TestPropertyMethodId = 24 },
                new TestProperty { TestPropertyId = 34, PropertyName = "Vanadium", TestPropertyCategoryId = 1, TestPropertyMethodId = 24 },
                new TestProperty { TestPropertyId = 35, PropertyName = "Ethanol, %vol.", TestPropertyCategoryId = 1, TestPropertyMethodId = 24 },
                new TestProperty { TestPropertyId = 36, PropertyName = "Methanol, %vol.", TestPropertyCategoryId = 1, TestPropertyMethodId = 24 },
                new TestProperty { TestPropertyId = 37, PropertyName = "Oxygenates, %vol.", TestPropertyCategoryId = 1, TestPropertyMethodId = 5 },
                new TestProperty { TestPropertyId = 38, PropertyName = "Total Acid Number, mg KOH/g", TestPropertyCategoryId = 1, TestPropertyMethodId = 5 },
                new TestProperty { TestPropertyId = 39, PropertyName = "Microcarbon Residue Test", TestPropertyCategoryId = 1, TestPropertyMethodId = 5 },
                new TestProperty { TestPropertyId = 40, PropertyName = "Oxidation Stability at 110°C", TestPropertyCategoryId = 1, TestPropertyMethodId = 12 }
          );
        }
    }
}
