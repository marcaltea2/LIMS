using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Applications.DTOs
{
    public class ApproversImagesDto
    {
        public int? TestedById { get; set; }
        public int? CertifiedById { get; set; }
        public int? ApprovedById { get; set; }
        public int? OICApprovedById { get; set; }

        public virtual UserImagesDto? TestedBy { get; set; }
        public virtual UserImagesDto? CertifiedBy { get; set; }
        public virtual UserImagesDto? ApprovedBy { get; set; }
        public virtual UserImagesDto? OICApprovedBy { get; set; }
    }
}
