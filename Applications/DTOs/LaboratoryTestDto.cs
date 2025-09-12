using Domain.Entities;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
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

        [ValidateNever]
        [Display(Name = "LTR Number")]
        public string LTRNumber { get; set; }

        [Required(ErrorMessage = "Test Date is required.")]
        [DataType(DataType.Date)]
        [Display(Name = "Test Date")]
        public DateTime TestDate { get; set; }

        [Required(ErrorMessage = "Date Received is required.")]
        [DataType(DataType.Date)]
        [Display(Name = "Date Received")]
        public DateTime DateReceived { get; set; } = DateTime.Today;

        [Required(ErrorMessage = "Date Tested is required.")]
        [DataType(DataType.Date)]
        [Display(Name = "Date Tested")]
        public DateTime DateTested { get; set; } = DateTime.Today;

        [Display(Name = "Barge Number")]
        public string? BargeNumber { get; set; }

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

        public bool IsCertified { get; set; }

        public bool IsApproved { get; set; }

        public bool IsActive { get; set; } = true;

        public bool IsArchived { get; set; } = false;

        public int CreatedBy { get; set; }

        public DateTime CreatedDate { get; set; }

        public int? ModifiedBy { get; set; }

        public DateTime? ModifiedDate { get; set; }

        // 🔗 Navigation properties
        public virtual SampleDto Sample { get; set; }
        [ValidateNever]
        public virtual UserDto? TestedBy { get; set; }
        [ValidateNever]
        public virtual UserDto? CertifiedBy { get; set; }
        [ValidateNever]
        public virtual UserDto? ApprovedBy { get; set; }
        [ValidateNever]
        public virtual UserDto? CreatedByUser { get; set; }
        [ValidateNever]
        public virtual UserDto? ModifiedByUser { get; set; }

        [Required(ErrorMessage = "Test Results is required is required.")]
        public virtual List<TestResultDto> TestResults { get; set; }
    }
}
