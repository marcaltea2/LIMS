using Applications.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Applications.DummyDatas
{
    public static class DummyLabLocations
    {
        public static List<LabLocationDto> LabLocations = new List<LabLocationDto>
        {
            new LabLocationDto
            {
                LabLocationId = 1,
                Name = "Petron Bataan Refinery",
                Site = "Limay Refinery Complex",
                Address = "Roman Super Highway, Barangay Alangan, Limay, Bataan, Philippines"
            },
            new LabLocationDto
            {
                LabLocationId = 2,
                Name = "Petron Pandacan Terminal",
                Site = "Fuel Additive Blending & Terminal",
                Address = "Pandacan, Manila, Metro Manila, Philippines"
            },
            new LabLocationDto
            {
                LabLocationId = 3,
                Name = "Petron Oil Depot – Poro Point",
                Site = "Northern Luzon Depot",
                Address = "Poro Point, San Fernando, La Union, Philippines"
            }
        };
    }
}
