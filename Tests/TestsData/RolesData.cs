using Applications.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tests.TestsData
{
    public static class RolesData
    {
        public static List<RoleDto> GetRoles()
        {
            return new List<RoleDto>{
                new RoleDto { id = 1, RoleName = "Admin" },
                new RoleDto { id = 2, RoleName = "Client" },
                new RoleDto { id = 3, RoleName = "Tester" },
                new RoleDto { id = 4, RoleName = "Certifier" },
                new RoleDto { id = 5, RoleName = "Approver" }
            };
        }
    }
}
