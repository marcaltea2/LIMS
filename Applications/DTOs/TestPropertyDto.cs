using Domain.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Applications.DTOs
{
    public class TestPropertyDto : BaseEntityDto
    {
        public int TestPropertyId { get; set; }


        [Required(ErrorMessage = "Property Name is required.")]
        [StringLength(50, ErrorMessage = "Property Name cannot exceed 50 characters.")]
        [Display(Name = "Property Name")]
        public string TestPropertyName { get; set; }
        [Required(ErrorMessage = "Property Category is required.")]
        [Display(Name = "Property Category")]
        public int TestPropertyCategoryId { get; set; }
        [Required(ErrorMessage = "Property Method is required.")]
        [Display(Name = "Property Method")]
        public int TestPropertyMethodId { get; set; }
        public bool IsActive { get; set; } = true;

        public TestPropertyCategoryDto? TestPropertyCategory { get; set; }
        public TestPropertyMethodDto? TestPropertyMethod { get; set; }
    }
}
