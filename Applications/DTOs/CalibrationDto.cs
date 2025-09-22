using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Applications.DTOs
{
    public class CalibrationDto
    {
        public int CalibrationId { get; set; }

        [Required(ErrorMessage = "Equipment is required")]
        [Display(Name = "Equipment")]
        public int EquipmentId { get; set; }

        [Required(ErrorMessage = "Calibration date is required")]
        [DataType(DataType.Date)]
        [Display(Name = "Calibration Date")]
        public DateTime CalibrationDate { get; set; }

        [Required(ErrorMessage = "Next calibration date is required")]
        [DataType(DataType.Date)]
        [Display(Name = "Next Calibration Date")]
        public DateTime NextCalibrationDate { get; set; }

        [Required(ErrorMessage = "Calibrated by is required")]
        [StringLength(100, ErrorMessage = "Calibrated by cannot exceed 100 characters")]
        [Display(Name = "Calibrated By")]
        public string CalibratedBy { get; set; } = string.Empty;

        [StringLength(500, ErrorMessage = "Remarks cannot exceed 500 characters")]
        [Display(Name = "Remarks")]
        public string? Remarks { get; set; }

        public int CreatedById { get; set; }

        public int? ModifiedById { get; set; }

        public DateTime? ModifiedDate { get; set; }

        public bool IsActive { get; set; } = true;

        [ValidateNever]
        public virtual EquipmentDto? Equipment { get; set; }
        [ValidateNever]
        public virtual UserDto? CreatedBy { get; set; }
        [ValidateNever]
        public virtual UserDto? ModifiedfBy { get; set; }
    }
}
