using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class ChainOfCustody
    {
        [Key]
        public int COCId { get; set; }
        public string COCNumber { get; set; }
        public int ClientId { get; set; }
        public bool IsRegularTAT { get; set; }
        public string? ORNumber { get; set; }
        public string? Comments { get; set; }
        public bool IsActive { get; set; }
        public int CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public int? ModifiedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }

        public virtual Client? Client { get; set; }

        public virtual ICollection<Sample> Samples { get; set; }
        public virtual User CreatedByUser { get; set; }
        public virtual User ModifiedByUser { get; set; }
    }
}
