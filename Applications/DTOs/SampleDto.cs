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

        [StringLength(200, ErrorMessage = "Sample source cannot exceed 200 characters.")]
        [Display(Name = "Sample Source")]
        public string? SampleSource { get; set; }

        [Required(ErrorMessage = "Sampled Date is required")]
        [DataType(DataType.Date)]
        [Display(Name = "Sampled Date")]
        public DateTime SampledDate { get; set; }

        [Required(ErrorMessage = "Quantity is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "Quantity must be greater than 0.")]
        public int Quantity { get; set; }

        [StringLength(200, ErrorMessage = "Test required cannot exceed 200 characters.")]
        [Display(Name = "Test Required")]
        public string? TestRequired { get; set; }

        [StringLength(500, ErrorMessage = "Notes cannot exceed 500 characters.")]
        public string? Notes { get; set; }

        [Display(Name = "Status")]
        public int StatusId { get; set; } = 1;

        public string? QRCode { get; set; }

        // Navigation properties
        [ValidateNever]
        public virtual ProductDto Product { get; set; }
        [ValidateNever]
        public virtual SampleStatusDto SampleStatus { get; set; }
        [ValidateNever]
        public virtual ChainOfCustodyDto ChainOfCustody { get; set; }
        [ValidateNever]
        public virtual LaboratoryTestDto? LaboratoryTest { get; set; }
    }
}
