using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class ApproversImages
    {
        public int? TestedById { get; set; }
        public int? CertifiedById { get; set; }
        public int? ApprovedById { get; set; }
        public int? OICApprovedById { get; set; }

        public virtual UserImages? TestedBy { get; set; }
        public virtual UserImages? CertifiedBy { get; set; }
        public virtual UserImages? ApprovedBy { get; set; }
        public virtual UserImages? OICApprovedBy { get; set; }
    }
}
