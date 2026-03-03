using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Applications.DTOs
{
    public class TestPropertyCategoryDto
    {
        public int TestPropertyCategoryId { get; set; }
        [Required(ErrorMessage = "Category Name is required.")]
        [StringLength(50, ErrorMessage = "Category Name cannot exceed 50 characters.")]
        [Display(Name = "Category Name")]
        public string TestPropertyCategoryName { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
