using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tests.Data
{
    public static class ClientData
    {
        public static List<Client> GetClients() => new()
        {
            new Client {
                    ClientId = 1,
                    ClientName = "ABC Labs",
                    ClientType = "Corporate",
                    ContactPerson = "John Doe",
                    IsActive = true
                },
                new Client {
                    ClientId = 2,
                    ClientName = "XYZ Pharma",
                    ClientType = "Individual",
                    ContactPerson = "Jane Smith",
                    IsActive = true
                },
                new Client {
                    ClientId = 3,
                    ClientName = "Metro Chemicals",
                    ClientType = "Corporate",
                    ContactPerson = "Robert Tan",
                    IsActive = false
                }
        };
    }
}
