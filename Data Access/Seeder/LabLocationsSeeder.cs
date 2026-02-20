using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data_Access.Seeder
{
    public class LabLocationsSeeder
    {
        public static void SeedLabLocations(ModelBuilder builder)
        {
            builder.Entity<LabLocation>().HasData(
                new LabLocation
                {
                    LabLocationId = 1,
                    Name = "Petron Research & Laboratory Center - Pandacan",
                    Code = "P", 
                    Site = "Manila",
                    Address = "Jesus, Manila, Philippines"
                },
            new LabLocation
                {
                    LabLocationId = 2,
                    Name = "Petron Research & Testing Center – Mandaue",
                    Code = "M",
                    Site = "Mandaue Terminal, Looc, Mandaue City, Cebu",
                    Address = "Petron Corporation Mandaue Terminal, Looc, Mandaue City, Cebu"
                },
            new LabLocation
                {
                    LabLocationId = 3,
                    Name = "Petron Research & Testing Center – Tagoloan",
                    Code = "T",
                    Site = "Tagoloan Terminal",
                    Address = "San Vicente, Casinglot, Tagoloan, Misamis Oriental"
                },
            new LabLocation
                {
                    LabLocationId = 4,
                    Name = "Petron Research & Testing Center – Harbor",
                    Code = "H",
                    Site = "Manila North Harbor Center",
                    Address = "Brgy. 128 Zone 10, Vitas, Tondo, Manila"
                }
            );
        }
    }
}
