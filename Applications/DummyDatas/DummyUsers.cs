using Applications.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Applications.DummyDatas
{
    public static class DummyUsers
    {
        public static List<UserDto> Users;

        static DummyUsers()
        {

            Users = new List<UserDto>
            {
                new UserDto
                {
                    id = 1,
                    Username = "jdoe",
                    Password = "P@ssword123",
                    FirstName = "John",
                    MiddleInitial = "A",
                    LastName = "Doe",
                    Email = "jdoe@example.com",
                    PRCLicenseNo = "PRC123456",
                    ClientId = 1,
                    RoleId = 2,
                    LabLocationId = 1
                },
                new UserDto
                {
                    id = 2,
                    Username = "msmith",
                    Password = "S3cret!",
                    FirstName = "Mary",
                    MiddleInitial = "B",
                    LastName = "Smith",
                    Email = "msmith@example.com",
                    PRCLicenseNo = "PRC789012",
                    ClientId = 2,
                    RoleId = 3,
                    LabLocationId = 2
                },
                new UserDto
                {
                    id = 3,
                    Username = "ajackson",
                    Password = "P@ssW0rd",
                    FirstName = "Alex",
                    MiddleInitial = "C",
                    LastName = "Jackson",
                    Email = "ajackson@example.com",
                    PRCLicenseNo = "PRC456789",
                    ClientId = null,
                    RoleId = 1,
                    LabLocationId = 3
                }
            };

            foreach (var user in Users)
            {
                user.Role = DummyRoles.Roles.FirstOrDefault(r => r.id == user.RoleId);
            }

            foreach (var user in Users)
            {
                user.Client = DummyClients.Clients.FirstOrDefault(c => c.ClientId == user.ClientId);
            }

            foreach (var user in Users)
            {
                user.LabLocation = DummyLabLocations.LabLocations.FirstOrDefault(l => l.LabLocationId == user.LabLocationId);
            }
        }
    }
}
