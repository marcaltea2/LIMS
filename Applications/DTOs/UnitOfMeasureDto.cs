using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Applications.DTOs
{
    public class UnitOfMeasureDto
    {
        public int UnitOfMeasureId { get; set; }

        [Required(ErrorMessage = "Unit of Measure Name is required")]
        [Display(Name = "UOM")]
        public string UnitOfMeasureName { get; set; }

        [Required(ErrorMessage = "Unit of Measure Code is required")]
        [Display(Name = "Code")]
        public string? UnitOfMeasureCode { get; set; }
        public string UnitOfMeasureType { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
