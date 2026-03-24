using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.Contracts;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class LaboratoryTest
    {
        [Key]
        public int LabTestId { get; set; }
        public Guid SampleId { get; set; }
        public string LTRNumber { get; set; }
        public DateTime DateReceived { get; set; }
        public DateTime DateTested { get; set; }
        public string? BargeNumber { get; set; }
        public string? Remarks { get; set; }
        public int? TestedById { get; set; }
        public int? CertifiedById { get; set; }
        public DateTime? DateCertified { get; set; }
        public int? ApprovedById { get; set; }
        public DateTime? DateApproved { get; set; }
        public int? OICApprovedById { get; set; }
        public DateTime? DateOICApproved { get; set; }
        public int? UomId { get; set; }
        public int? Quantity { get; set; }
        public int EquipmentId { get; set; }
        public bool IsCertified { get; set; }
        public bool IsApproved { get; set; }
        public bool IsOICApproved { get; set; }
        public bool IsActive { get; set; }
        public bool IsArchived { get; set; }

        public bool IsReturned { get; set; }
        public int? ReturnedById { get; set; }
        public DateTime? DateReturned { get; set; }

        public int? StatusId { get; set; }

        public int CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public int? ModifiedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }

        public virtual Sample Sample { get; set; }
        public virtual User? TestedBy { get; set; }
        public virtual User? CertifiedBy { get; set; }
        public virtual User? ApprovedBy { get; set; }
        public virtual User? OICApprovedBy { get; set; }
        public virtual User? ReturnedBy { get; set; }
        public virtual ICollection<TestResult> TestResults { get; set; }
        public virtual ICollection<SampleHistory> SampleHistories { get; set; }
        public virtual User CreatedByUser { get; set; }
        public virtual User? ModifiedByUser { get; set; }
        public virtual UnitOfMeasure? UOM { get; set; }
        public virtual Equipment Equipment { get; set; }
        public virtual SampleStatus? SampleStatus { get; set; }
    }
}
