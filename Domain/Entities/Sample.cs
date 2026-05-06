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
        public string SampleSource { get; set; }
        public DateTime SampledDate { get; set; }
        public int UomId { get; set; }
        public int Quantity { get; set; }
        public int TestPropertyCategoryId { get; set; }
        public string Notes { get; set; }
        public int StatusId { get; set; }
        public string? QRCode { get; set; }

        public bool IsReturned { get; set; }
        public DateTime? DateReturned { get; set; }
        public int? ReturnedById { get; set; }
        public string? Remarks { get; set; }

        public bool IsReceived { get; set; }
        public DateTime? DateReceived { get; set; }
        public int? ReceivedById { get; set; }

        public virtual Product Product { get; set; }
        public virtual SampleStatus SampleStatus { get; set; }
        public virtual ChainOfCustody ChainOfCustody { get; set; }
        public virtual LaboratoryTest? LaboratoryTest { get; set; }
        public virtual TestPropertyCategory? TestPropertyCategory { get; set; }
        public virtual User? ReturnedBy { get; set; }
        public virtual User? ReceivedBy { get; set; }
        public virtual UnitOfMeasure? UOM { get; set; }
        public virtual ICollection<SampleHistory> SampleHistories { get; set; }
    }
}
