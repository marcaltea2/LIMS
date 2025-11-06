using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tests.Data
{
    public class LabLocationData
    {
        public static List<LabLocation> GetLabs() => new()
        {
            new LabLocation { LabLocationId = 1, Name = "Main Lab", Site = "Manila", Address = "Makati City" },
            new LabLocation { LabLocationId = 2, Name = "Petron Lab", Site = "Batangas", Address = "Refinery Site" },
            new LabLocation { LabLocationId = 3, Name = "Shell Lab", Site = "Pasig", Address = "Ortigas Center" }
        };
    }
}
