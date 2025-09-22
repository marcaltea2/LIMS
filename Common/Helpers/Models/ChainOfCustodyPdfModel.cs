using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Common.Helpers.Models
{
    public class ChainOfCustodyPdfModel
    {
        public int COCId { get; set; }
        public string ClientName { get; set; } = string.Empty;
        public string ORNumber { get; set; } = string.Empty;
        public string Comments { get; set; } = string.Empty;
        public bool IsRegularTAT { get; set; }
        public List<SamplePdfModel> Samples { get; set; } = new();
    }

    public class SamplePdfModel
    {
        public string QRCode { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public string SampleSource { get; set; } = string.Empty;
        public DateTime SampledDate { get; set; }
        public int Quantity { get; set; }
        public string TestRequired { get; set; } = string.Empty;
        public string Notes { get; set; } = string.Empty;
    }
}
