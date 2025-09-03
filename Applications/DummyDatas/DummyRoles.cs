using Applications.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Applications.DummyDatas
{
    public static class DummyRoles
    {
        public static List<RoleDto> Roles = new List<RoleDto>
        {
            new RoleDto
            {
                id = 1,
                RoleName = "Admin"
            },
            new RoleDto
            {
                id = 2,
                RoleName = "Tester"
            },
            new RoleDto
            {
                id = 3,
                RoleName = "Certifier"
            },
            new RoleDto
            {
                id = 4,
                RoleName = "Approver"
            }
        };
    }
}
