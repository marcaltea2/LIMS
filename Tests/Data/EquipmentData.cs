using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tests.Data
{
    public static class EquipmentData
    {
        public static List<Equipment> GetEquipments() => new()
        {
            new Equipment { EquipmentId = 1, Name = "Viscometer", Model = "VSC-100", LabLocationId = 1, IsActive = true },
            new Equipment { EquipmentId = 2, Name = "pH Meter", Model = "PH-500", LabLocationId = 2, IsActive = true },
            new Equipment { EquipmentId = 3, Name = "Spectrometer", Model = "SP-900", LabLocationId = 3, IsActive = false }
        };
    }
}
