using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Applications.DTOs
{
    public class EquipmentDto : BaseEntityDto
    {
        public int EquipmentId { get; set; }

        [Required(ErrorMessage = "Name is required.")]
        [StringLength(100, ErrorMessage = "Name must not exceed 100 characters.")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Model is required.")]
        [StringLength(100, ErrorMessage = "Model must not exceed 100 characters.")]
        public string Model { get; set; } = string.Empty;

        [Required(ErrorMessage = "Equipment status is required.")]
        [Display(Name = "Equipment Status")]
        public int EquipStatusId { get; set; }

        [Display(Name = "Laboratory Location")]
        public int? LabLocationId { get; set; }

        public bool IsActive { get; set; } = true;

        public LabLocationDto? LabLocation { get; set; }

        [ValidateNever]
        public EquipmentStatusDto EquipmentStatus { get; set; }
    }
}
