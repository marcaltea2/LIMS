using Applications.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Applications.DummyDatas
{
    public static class DummyClients
    {
        public static List<ClientDto> Clients = new List<ClientDto>
        {
            new ClientDto
            {
                ClientId = 1,
                ClientName = "Manila Bay Corporation",
                ClientAddress = "123 Roxas Blvd, Ermita, Manila, Philippines",
                ContactPerson = "Juan Dela Cruz",
                ClientType = "Internal",
                PhoneNo = "+63-2-1234-5678",
                FaxNo = "+63-2-8765-4321"
            },
            new ClientDto
            {
                ClientId = 2,
                ClientName = "Cebu Tech Solutions",
                ClientAddress = "45 Osmeña Blvd, Cebu City, Philippines",
                ContactPerson = "Maria Clara",
                ClientType = "Internal",
                PhoneNo = "+63-32-2345-6789",
                FaxNo = "+63-32-9876-5432"
            },
            new ClientDto
            {
                ClientId = 3,
                ClientName = "Davao Water Supply",
                ClientAddress = "77 Quirino Ave, Davao City, Philippines",
                ContactPerson = "Jose Rizal",
                ClientType = "External",
                PhoneNo = "+63-82-3456-7890",
                FaxNo = "+63-82-0987-6543"
            },
            new ClientDto
            {
                ClientId = 4,
                ClientName = "Palawan Logistics",
                ClientAddress = "10 Malvar St, Puerto Princesa, Philippines",
                ContactPerson = "Liza Soberano",
                ClientType = "Internal",
                PhoneNo = "+63-48-4567-8901",
                FaxNo = "+63-48-1098-7654"
            },
            new ClientDto
            {
                ClientId = 5,
                ClientName = "Baguio Electronics",
                ClientAddress = "150 Session Rd, Baguio City, Philippines",
                ContactPerson = "Coco Martin",
                ClientType = "External",
                PhoneNo = "+63-74-5678-9012",
                FaxNo = "+63-74-2109-8765"
            }
        };
    }
}
