using Applications.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tests.TestsData
{
    public static class ClientsData
    {
        public static List<ClientDto> GetClients()
        {
            return new List<ClientDto>
            {
                new ClientDto
                {
                    ClientId = 1,
                    ClientName = "Shell Philippines",
                    ClientAddress = "6750 Ayala Avenue, Makati City, Philippines",
                    ContactPerson = "Juan Dela Cruz",
                    ClientType = "Corporate",
                    PhoneNo = "+63 2 8877 6500",
                    FaxNo = "+63 2 8877 6600",
                    IsActive = true
                },
                new ClientDto
                {
                    ClientId = 2,
                    ClientName = "Caltex Philippines",
                    ClientAddress = "5/F 6750 Building, Ayala Avenue, Makati City, Philippines",
                    ContactPerson = "Ana Lopez",
                    ClientType = "Corporate",
                    PhoneNo = "+63 2 8899 7600",
                    FaxNo = "+63 2 8899 7700",
                    IsActive = true
                }
            };
        }
    }
}
