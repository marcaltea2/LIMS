using Applications.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tests.TestsData
{
    public static class LabLocationData
    {
        public static List<LabLocationDto> GetLabLocations()
        {
            return new List<LabLocationDto>
            {
                new LabLocationDto
                {
                    LabLocationId = 1,
                    Name = "Central Laboratory",
                    Site = "Makati Head Office",
                    Address = "7844 Makati Avenue, Makati City, Philippines"
                },
                new LabLocationDto
                {
                    LabLocationId = 2,
                    Name = "Petron Refinery Lab",
                    Site = "Limay Bataan",
                    Address = "Petron Bataan Refinery Complex, Limay, Bataan, Philippines"
                },
                new LabLocationDto
                {
                    LabLocationId = 3,
                    Name = "Visayas Regional Lab",
                    Site = "Cebu City",
                    Address = "North Reclamation Area, Cebu City, Cebu, Philippines"
                },
                new LabLocationDto
                {
                    LabLocationId = 4,
                    Name = "Mindanao Testing Facility",
                    Site = "Davao City",
                    Address = "Km 11, Sasa, Davao City, Philippines"
                },
                new LabLocationDto
                {
                    LabLocationId = 5,
                    Name = "R&D Laboratory",
                    Site = "Batangas",
                    Address = "Petron Terminal, Tabangao, Batangas City, Philippines"
                }
            };
        }
    }
}
