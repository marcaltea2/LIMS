using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Common.Helpers.Models
{
    public class LaboratoryTestsCounts
    {
        public int TotalApprovedCount { get; set; }
        public int TotalApprovedByClientId { get; set; }
        public int TotalArchivedCount { get; set; }
        public int NotCertifiedByClientIdCount { get; set; }
        public int CertifiedNotApprovedByClientIdCount { get; set; }
        public int NotCertifiedCount { get; set; }
        public int NotCertifiedByUserIdCount { get; set; }
        public int CertifiedNotApprovedByUserIdCount { get; set; }
        public int ForApprovalByUserIdCount { get; set; }
    }
}
