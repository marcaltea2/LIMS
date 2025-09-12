using Domain.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Applications.DTOs
{
    public class LaboratoryTestDto
    {
        public int LabTestId { get; set; }

        [Required]
        [Display(Name = "Sample")]
        public Guid SampleId { get; set; }

        [Required(ErrorMessage = "LTR Number is required.")]
        [StringLength(50, ErrorMessage = "LTR Number cannot exceed 50 characters.")]
        [Display(Name = "LTR Number")]
        public string LTRNumber { get; set; }

        [Required(ErrorMessage = "Test Date is required.")]
        [DataType(DataType.Date)]
        [Display(Name = "Test Date")]
        public DateTime TestDate { get; set; }

        [Required(ErrorMessage = "Date Received is required.")]
        [DataType(DataType.Date)]
        [Display(Name = "Date Received")]
        public DateTime DateReceived { get; set; }

        [Required(ErrorMessage = "Date Tested is required.")]
        [DataType(DataType.Date)]
        [Display(Name = "Date Tested")]
        public DateTime DateTested { get; set; }

        [Required(ErrorMessage = "Barge Number is required.")]
        [StringLength(100, ErrorMessage = "Barge Number cannot exceed 100 characters.")]
        [Display(Name = "Barge Number")]
        public string BargeNumber { get; set; }

        [StringLength(500, ErrorMessage = "Remarks cannot exceed 500 characters.")]
        [Display(Name = "Remarks")]
        public string? Remarks { get; set; }

        [Display(Name = "Tested By")]
        public int? TestedById { get; set; }

        [Display(Name = "Certified By")]
        public int? CertifiedById { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Date Certified")]
        public DateTime? DateCertified { get; set; }

        [Display(Name = "Approved By")]
        public int? ApprovedById { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Date Approved")]
        public DateTime? DateApproved { get; set; }

        public bool IsActive { get; set; } = true;

        public bool IsArchived { get; set; } = false;

        // 🔗 Navigation properties
        public virtual SampleDto Sample { get; set; }
        public virtual UserDto? TestedBy { get; set; }
        public virtual UserDto? CertifiedBy { get; set; }
        public virtual UserDto? ApprovedBy { get; set; }
    }
}
