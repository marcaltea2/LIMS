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
        public string ClientName { get; set; }
        public string ORNumber { get; set; }
        public string Comments { get; set; }
        public bool IsRegularTAT { get; set; }
        public List<SamplePdfModel> Samples { get; set; } = new();
    }

    public class SamplePdfModel
    {
        public string QRCode { get; set; }
        public string ProductName { get; set; }
        public string SampleSource { get; set; }
        public DateTime SampledDate { get; set; }
        public int Quantity { get; set; }
        public string TestRequired { get; set; }
        public string Notes { get; set; }
    }
}
