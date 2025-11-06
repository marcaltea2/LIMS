using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tests.Data
{
    public static class RoleData
    {
        public static List<Role> GetRoles() => new()
        {
            new Role { Id = 1, RoleName = "Admin", Name = "Admin", NormalizedName = "ADMIN" },
            new Role { Id = 2, RoleName = "Client", Name = "Client", NormalizedName = "CLIENT" },
            new Role { Id = 3, RoleName = "Tester", Name = "Tester", NormalizedName = "TESTER" }
        };
    }
}
