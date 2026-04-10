using Applications.Enums;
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

        [Required(ErrorMessage = "Date Received is required.")]
        [DataType(DataType.DateTime)]
        [Display(Name = "Date Received")]
        public DateTime DateReceived { get; set; }

        [Required(ErrorMessage = "Date Tested is required.")]
        [DataType(DataType.Date)]
        [Display(Name = "Date Tested")]
        public DateTime DateTested { get; set; } = DateTime.Now;

        [Display(Name = "Barge Number")]
        public string? BargeNumber { get; set; }

        [StringLength(500, ErrorMessage = "Remarks cannot exceed 500 characters.")]
        [Display(Name = "Remarks")]
        public string? Remarks { get; set; }

        [Display(Name = "Tested By")]
        [Required(ErrorMessage = "Tester is required.")]
        public int? TestedById { get; set; }

        [Required(ErrorMessage = "Certifier is required.")]
        [Display(Name = "Certified By")]
        public int CertifiedById { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Date Certified")]
        public DateTime? DateCertified { get; set; }

        //[Required(ErrorMessage = "Approver is required.")]
        [Display(Name = "Approved By")]
        public int? ApprovedById { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Date Approved")]
        public DateTime? DateApproved { get; set; }

        [Display(Name = "OIC Approved By")]
        public int? OICApprovedById { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Date OIC Approved")]
        public DateTime? DateOICApproved { get; set; }

        [Display(Name = "UOM")]
        public int? UomId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Quantity must be greater than 0.")]
        [Display(Name = "Service Hours")]
        public int? Quantity { get; set; }

        [Required(ErrorMessage = "Equipment is required")]
        [Display(Name = "Equipment")]
        public int? EquipmentId { get; set; }

        public bool IsCertified { get; set; }

        public bool IsApproved { get; set; }
        public bool IsOICApproved { get; set; }

        public bool IsActive { get; set; } = true;

        public bool IsArchived { get; set; } = false;

        public bool IsReturned { get; set; }
        public int? ReturnedById { get; set; }
        public DateTime? DateReturned { get; set; }

        public int? StatusId { get; set; }

        public int CreatedBy { get; set; }

        public DateTime CreatedDate { get; set; }

        public int? ModifiedBy { get; set; }

        public DateTime? ModifiedDate { get; set; }

        // 🔗 Navigation properties
        public IEnumerable<SampleHistoryDto> AllHistories => SampleHistories?
              .OrderByDescending(h => h.TimeStamp)
            ?? Enumerable.Empty<SampleHistoryDto>();

        public SampleHistoryDto? LatestReturnHistory => SampleHistories?
            .Where(h => h.Action == SampleHistoryActions.Returned.ToString())
            .OrderByDescending(h => h.TimeStamp)
            .FirstOrDefault();

        public SampleHistoryDto? LatestOICHistory => SampleHistories?
            .Where(h => h.Action == SampleHistoryActions.AssignedOIC.ToString())
            .OrderByDescending(h => h.TimeStamp)
            .FirstOrDefault();

        [ValidateNever]
        public virtual SampleDto Sample { get; set; }
        [ValidateNever]
        public virtual UserDto? TestedBy { get; set; }
        [ValidateNever]
        public virtual UserDto? CertifiedBy { get; set; }
        [ValidateNever]
        public virtual UserDto? ApprovedBy { get; set; }
        [ValidateNever]
        public virtual UserDto? OICApprovedBy { get; set; }
        [ValidateNever]
        public virtual UserDto? ReturnedBy { get; set; }
        [ValidateNever]
        public virtual UserDto? CreatedByUser { get; set; }
        [ValidateNever]
        public virtual UserDto? ModifiedByUser { get; set; }

        [Required(ErrorMessage = "Test Results is required is required.")]
        public virtual List<TestResultDto> TestResults { get; set; }
        [ValidateNever]
        public virtual List<SampleHistoryDto> SampleHistories { get; set; }
        [ValidateNever]
        public virtual UnitOfMeasureDto? UOM { get; set; }
        [ValidateNever]
        public virtual EquipmentDto Equipment {get; set;}
        [ValidateNever]
        public virtual SampleStatusDto? SampleStatus { get; set; }

    }
}
