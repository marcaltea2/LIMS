using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Common.Helpers.Models
{
    public class SamplesList
    {
        public Guid SampleId { get; set; }
        public int LabTestId { get; set; }
        public int COCId { get; set; }
        public string COCNumber { get; set; } = string.Empty;
        public bool IsRegularTAT { get; set; }
        public string ClientName { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public string SampleSource { get; set; } = string.Empty;
        public DateTime SampledDate { get; set; }
        public int Quantity { get; set; }
        public string RequestedBy { get; set; } = string.Empty;
        public string TestedBy { get; set; } = string.Empty;
        public int StatusId { get; set; }
        public string Status { get; set; } = string.Empty;
        public string LabTestNumber { get; set; } = string.Empty;
        public string RequestStatus { get; set; }
        public string Remarks { get; set; }
        public string Notes { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public bool IsReceived { get; set; }
        public DateTime? DateReceived { get; set; }
        public bool IsReturned { get; set; }
        public DateTime? DateReturned { get; set; }
        public bool IsApproved { get; set; }
        public DateTime? DateApproved { get; set; }
    }
}
