using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class SampleHistory
    {
        [Key]
        public Guid SampleHistoryId { get; set; }
        public Guid SampleId { get; set; }
        public int? LabTestId { get; set; } 
        public string Action { get; set; }
        public int UserId { get; set; }
        public int RoleId { get; set; } // This stores currrent role during action
        public string? Remarks { get; set; }
        public DateTime TimeStamp { get; set; } = DateTime.UtcNow;

        public virtual User? User { get; set; }
        public virtual Role? Role { get; set; }
        public virtual Sample? Sample { get; set; }
        public virtual LaboratoryTest? LaboratoryTest { get; set; }
    }
}
