using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data_Access.Seeder
{
    public class EquipmentStatusSeeder
    {
        public static void SeedEquipmentStatus(ModelBuilder builder)
        {
            builder.Entity<EquipmentStatus>().HasData(
                new EquipmentStatus { EquipStatusId = 1, StatusName = "Available" },
                new EquipmentStatus { EquipStatusId = 2, StatusName = "In Use" },
                new EquipmentStatus { EquipStatusId = 3, StatusName = "Under Maintenance" },
                new EquipmentStatus { EquipStatusId = 4, StatusName = "Decommissioned" }
            );
        }
    }
}
