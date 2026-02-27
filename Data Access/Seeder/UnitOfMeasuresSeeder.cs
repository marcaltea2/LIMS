using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data_Access.Seeder
{
    public class UnitOfMeasuresSeeder
    {
        public static void SeedUnitOfMeasures(ModelBuilder builder)
        {
            builder.Entity<UnitOfMeasure>().HasData(
                new UnitOfMeasure
                {
                    UnitOfMeasureId = 1,
                    UnitOfMeasureName = "Liters",
                    UnitOfMeasureCode = "L",
                    UnitOfMeasureType = "Quantity",
                },
            new UnitOfMeasure
            {
                UnitOfMeasureId = 2,
                UnitOfMeasureName = "Sample Tube",
                UnitOfMeasureCode = "ST",
                UnitOfMeasureType = "Quantity",
            },
            new UnitOfMeasure
            {
                UnitOfMeasureId = 3,
                UnitOfMeasureName = "Sample Bottle",
                UnitOfMeasureCode = "SB",
                UnitOfMeasureType = "Quantity",
            },
            new UnitOfMeasure
            {
                UnitOfMeasureId = 4,
                UnitOfMeasureName = "Hours",
                UnitOfMeasureCode = "H",
                UnitOfMeasureType = "Service Hour",
            },
            new UnitOfMeasure
            {
                UnitOfMeasureId = 5,
                UnitOfMeasureName = "Days",
                UnitOfMeasureCode = "D",
                UnitOfMeasureType = "Service Hour",
            },
            new UnitOfMeasure
            {
                UnitOfMeasureId = 6,
                UnitOfMeasureName = "Months",
                UnitOfMeasureCode = "M",
                UnitOfMeasureType = "Service Hour",
            },
            new UnitOfMeasure
            {
                UnitOfMeasureId = 7,
                UnitOfMeasureName = "Kilometers",
                UnitOfMeasureCode = "KM",
                UnitOfMeasureType = "Service Hour",
            }
            );
        }
    }
}
