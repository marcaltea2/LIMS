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
    public class ChainOfCustodyDto
    {
        public int COCId { get; set; }

        [ValidateNever]
        [Display(Name = "COC Number")]
        public string COCNumber { get; set; }

        [Required(ErrorMessage = "Client is required.")]
        [Display(Name = "Client")]
        public int ClientId { get; set; }

        [Display(Name = "Regular TAT")]
        public bool IsRegularTAT { get; set; } = true;
        [Display(Name = "Rush TAT")]
        public bool IsRushTAT => !IsRegularTAT;

        [StringLength(50, ErrorMessage = "OR Number cannot exceed 50 characters.")]
        [Display(Name = "OR Number")]
        public string? ORNumber { get; set; }

        [StringLength(500, ErrorMessage = "Comments cannot exceed 500 characters.")]
        public string? Comments { get; set; }

        public bool IsActive { get; set; } = true;

        public int CreatedBy { get; set; }

        public DateTime CreatedDate { get; set; }

        public int? ModifiedBy { get; set; }

        public DateTime? ModifiedDate { get; set; }

        // Navigation properties
        [ValidateNever]
        public virtual ClientDto? Client { get; set; }
        public virtual List<SampleDto> Samples { get; set; }
        [ValidateNever]
        public virtual UserDto? CreatedByUser { get; set; }
        [ValidateNever]
        public virtual UserDto? ModifiedByUser { get; set; }

        public string TATTypeDisplay => IsRegularTAT ? "Regular TAT" : "Rush TAT";
    }
}
