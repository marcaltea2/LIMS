using Applications.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tests.TestsData
{
    public static class UsersData
    {
        public static List<UserDto> GetUsers() 
        {
            return new List<UserDto>
            {
                new UserDto
                {
                    id = 1,
                    Username = "adminuser",
                    Password = "Admin@123",
                    FirstName = "Juan",
                    MiddleInitial = "D",
                    LastName = "Cruz",
                    Email = "admin@petron.com",
                    PRCLicenseNo = null,
                    ClientId = null, // internal user
                    RoleId = 1, // Admin
                    LabLocationId = 1, // Central Laboratory
                    IsInternal = true,
                    IsActive = true,
                    Role = RolesData.GetRoles().FirstOrDefault(r => r.id == 1), // Admin role
                    LabLocation =  LabLocationData.GetLabLocations().FirstOrDefault(l => l.LabLocationId == 1) // Central Laboratory
                },
                new UserDto
                {
                    id = 2,
                    Username = "clientuser",
                    Password = "Client@123",
                    FirstName = "Maria",
                    MiddleInitial = "S",
                    LastName = "Lopez",
                    Email = "maria.lopez@petronclient.com",
                    PRCLicenseNo = null,
                    ClientId = 1, // linked to Client dummy data
                    RoleId = 2, // Client
                    LabLocationId = null,
                    IsInternal = false,
                    IsActive = true,
                    Role = RolesData.GetRoles().FirstOrDefault(r => r.id == 2), // Client role
                    Client = ClientsData.GetClients().FirstOrDefault(c => c.ClientId == 1) // Shell Philippines
                },
                new UserDto
                {
                    id = 3,
                    Username = "tester1",
                    Password = "Tester@123",
                    FirstName = "Mark",
                    MiddleInitial = "T",
                    LastName = "Reyes",
                    Email = "mark.reyes@petronlab.com",
                    PRCLicenseNo = "PRC-123456",
                    ClientId = null,
                    RoleId = 3, // Tester
                    LabLocationId = 2, // Petron Refinery Lab
                    IsInternal = true,
                    IsActive = true,
                    Role = RolesData.GetRoles().FirstOrDefault(r => r.id == 3), // Tester role
                    LabLocation = LabLocationData.GetLabLocations().FirstOrDefault(l => l.LabLocationId == 2) // Petron Refinery Lab
                },
                new UserDto
                {
                    id = 4,
                    Username = "certifier1",
                    Password = "Certify@123",
                    FirstName = "Angela",
                    MiddleInitial = "R",
                    LastName = "Santos",
                    Email = "angela.santos@petronlab.com",
                    PRCLicenseNo = "PRC-654321",
                    ClientId = null,
                    RoleId = 4, // Certifier
                    LabLocationId = 3, // Visayas Regional Lab
                    IsInternal = true,
                    IsActive = true,
                    Role = RolesData.GetRoles().FirstOrDefault(r => r.id == 4), // Certifier role
                    LabLocation = LabLocationData.GetLabLocations().FirstOrDefault(l => l.LabLocationId == 3) // Visayas Regional Lab
                },
                new UserDto
                {
                    id = 5,
                    Username = "approver1",
                    Password = "Approve@123",
                    FirstName = "Roberto",
                    MiddleInitial = "M",
                    LastName = "Villanueva",
                    Email = "roberto.villanueva@petronlab.com",
                    PRCLicenseNo = "PRC-789012",
                    ClientId = null,
                    RoleId = 5, // Approver
                    LabLocationId = 4, // Mindanao Testing Facility
                    IsInternal = true,
                    IsActive = true,
                    Role = RolesData.GetRoles().FirstOrDefault(r => r.id == 5), // Approver role
                    LabLocation = LabLocationData.GetLabLocations().FirstOrDefault(l => l.LabLocationId == 4) // Mindanao Testing Facility
                }
            };
        }
    }
}
