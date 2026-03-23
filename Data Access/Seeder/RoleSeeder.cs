using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data_Access.Seeder
{
    public static class RoleSeeder
    {
        public static void SeedRoles(ModelBuilder builder)
        {
            builder.Entity<Role>().HasData(
                new Role
                {
                    Id = 1,
                    RoleName = "Admin",
                    Name = "Admin",
                    NormalizedName = "ADMIN",
                    ConcurrencyStamp = Guid.NewGuid().ToString()
                },
                new Role
                {
                    Id = 2,
                    RoleName = "Client",
                    Name = "Client",
                    NormalizedName = "CLIENT",
                    ConcurrencyStamp = Guid.NewGuid().ToString()
                },
                new Role
                {
                    Id = 3,
                    RoleName = "Tester",
                    Name = "Tester",
                    NormalizedName = "TESTER",
                    ConcurrencyStamp = Guid.NewGuid().ToString()
                },
                new Role
                {
                    Id = 4,
                    RoleName = "Certifier",
                    Name = "Certifier",
                    NormalizedName = "CERTIFIER",
                    ConcurrencyStamp = Guid.NewGuid().ToString()
                },
                new Role
                {
                    Id = 5,
                    RoleName = "Approver",
                    Name = "Approver",
                    NormalizedName = "APPROVER",
                    ConcurrencyStamp = Guid.NewGuid().ToString()
                },
                new Role
                {
                    Id = 6,
                    RoleName = "OIC",
                    Name = "OIC",
                    NormalizedName = "OIC",
                    ConcurrencyStamp = Guid.NewGuid().ToString()
                }
            );
        }
    }
}
