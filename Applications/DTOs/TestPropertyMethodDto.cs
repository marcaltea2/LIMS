using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Applications.DTOs
{
    public class TestPropertyMethodDto : BaseEntityDto
    {
        public int TestPropertyMethodId { get; set; }

        [Required(ErrorMessage = "Method Name is required.")]
        [StringLength(50, ErrorMessage = "Method Name cannot exceed 50 characters.")]
        [Display(Name = "Method Name")]
        public string TestPropertyMethodName { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
