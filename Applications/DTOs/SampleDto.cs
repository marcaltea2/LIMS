using Applications.Enums;
using Domain.Entities;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Applications.DTOs
{
    public class SampleDto
    {
        public Guid SampleId { get; set; } = Guid.NewGuid();

        public int COCId { get; set; }

        [Required(ErrorMessage = "Product is required.")]
        [Display(Name = "Product")]
        public int ProductId { get; set; }

        [Required(ErrorMessage = "Sample Source is required")]
        [StringLength(200, ErrorMessage = "Sample source cannot exceed 200 characters.")]
        [Display(Name = "Sample Source")]
        public string SampleSource { get; set; }

        [Required(ErrorMessage = "Sampled Date is required")]
        [DataType(DataType.Date)]
        [Display(Name = "Sampled Date")]
        public DateTime SampledDate { get; set; }

        [Required(ErrorMessage = "Unit of Measure is required")]
        [Display(Name = "UOM")]
        public int UomId { get; set;}

        [Required(ErrorMessage = "Quantity is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "Quantity must be greater than 0.")]
        public int Quantity { get; set; }

        [Required(ErrorMessage = "Test Required is required")]
        [Display(Name = "Test Required")]
        public int TestPropertyCategoryId { get; set; }

        [Required(ErrorMessage = "Notes is required")]
        [StringLength(500, ErrorMessage = "Notes cannot exceed 500 characters.")]
        public string Notes { get; set; }

        [Display(Name = "Status")]
        public int StatusId { get; set; } = 7;

        public string? QRCode { get; set; }

        [Display(Name = "Return")]
        public bool IsReturned { get; set; }
        [Display(Name = "Date Returned")]
        public DateTime? DateReturned { get; set; }
        public int? ReturnedById { get; set; }

        [Required(ErrorMessage = "Remarks is required")]
        [StringLength(200, ErrorMessage = "Remarks cannot exceed 200 characters.")]
        [Display(Name = "Remarks")]
        public string? Remarks { get; set; }

        [Display(Name = "Received")]
        public bool IsReceived { get; set; }
        [Display(Name = "Date Received")]
        public DateTime? DateReceived { get; set; }
        public int? ReceivedById { get; set; }


        // Navigation properties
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
        public virtual ProductDto Product { get; set; }
        [ValidateNever]
        public virtual SampleStatusDto SampleStatus { get; set; }
        [ValidateNever]
        public virtual ChainOfCustodyDto ChainOfCustody { get; set; }
        [ValidateNever]
        public virtual LaboratoryTestDto? LaboratoryTest { get; set; }
        [ValidateNever]
        public virtual TestPropertyCategory? TestPropertyCategory { get; set; }
        [ValidateNever]
        public virtual UserDto? ReturnedBy { get; set; }
        [ValidateNever]
        public virtual UserDto? ReceivedBy { get; set; }
        [ValidateNever] 
        public UnitOfMeasureDto? UOM { get; set; }
        [ValidateNever]
        public virtual List<SampleHistoryDto> SampleHistories { get; set; }

    }
}
