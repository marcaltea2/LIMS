using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tests.Data
{
    public static class UserData
    {
        public static List<User> GetUsers() => new()
        {
            new User
                {
                    Id = 1,
                    UserName = "admin.user",
                    NormalizedUserName = "ADMIN.USER",
                    FirstName = "Admin",
                    MiddleInitial = "A",
                    LastName = "User",
                    Email = "admin@example.com",
                    NormalizedEmail = "ADMIN@EXAMPLE.COM",
                    RoleId = 1, // Example: Admin role
                    ClientId = null,
                    LabLocationId = 1,
                    IsInternal = true,
                    IsActive = true
                },
                new User
                {
                    Id = 2,
                    UserName = "lab.tech",
                    NormalizedUserName = "LAB.TECH",
                    FirstName = "John",
                    MiddleInitial = "B",
                    LastName = "Doe",
                    Email = "labtech@example.com",
                    NormalizedEmail = "LABTECH@EXAMPLE.COM",
                    RoleId = 2, // Example: Lab Technician
                    ClientId = null,
                    LabLocationId = 1,
                    IsInternal = true,
                    IsActive = true
                },
                new User
                {
                    Id = 3,
                    UserName = "client.user",
                    NormalizedUserName = "CLIENT.USER",
                    FirstName = "Jane",
                    MiddleInitial = "C",
                    LastName = "Smith",
                    Email = "client@example.com",
                    NormalizedEmail = "CLIENT@EXAMPLE.COM",
                    RoleId = 3, // Example: Client
                    ClientId = 1,
                    LabLocationId = null,
                    IsInternal = false,
                    IsActive = true
                }
        };
    }
}
