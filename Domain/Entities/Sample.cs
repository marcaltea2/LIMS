using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class Sample
    {
        public Guid SampleId { get; set; }
        public int COCId { get; set; }
        public int ProductId { get; set; }
        public string? SampleSource { get; set; }
        public DateTime SampledDate { get; set; }
        public int Quantity { get; set; }
        public string? TestRequired { get; set; }
        public string? Notes { get; set; }
        public int StatusId { get; set; }
        public string? QRCode { get; set; }

        public virtual Product Product { get; set; }
        public virtual SampleStatus SampleStatus { get; set; }
        public virtual ChainOfCustody ChainOfCustody { get; set; }
        public virtual LaboratoryTest? LaboratoryTest { get; set; }
    }
}
