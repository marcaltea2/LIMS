using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class LabLocation : BaseEntity
    {
        [Key]
        public int LabLocationId { get; set; }
        public string Name { get; set; }
        public string Code { get; set; }
        public string? LogoPath { get; set; }
        public string Site { get; set; }
        public string Address { get; set; }
        public string? PhoneNo { get; set; }
        public string? FaxNo { get; set; }
        public bool IsActive { get; set; }
    }
}
