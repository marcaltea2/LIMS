using Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class Client
    {
        [Key]
        public int ClientId { get; set; }
        public string ClientName { get; set; }
        public string ClientCode { get; set; } = string.Empty;
        public string? ClientAddress { get; set; }
        public string ContactPerson { get; set; }
        public string ClientType { get; set; }
        public string? PhoneNo { get; set; }
        public string? FaxNo { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
