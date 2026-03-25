using Applications.ValidationAttributes;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Applications.DTOs
{
    public class LabLocationDto : BaseEntityDto
    {
        [Key]
        public int LabLocationId { get; set; }

        [Required(ErrorMessage = "Lab Location Name is required.")]
        [StringLength(100, ErrorMessage = "Lab Location Name cannot exceed 100 characters.")]
        [Display(Name = "Laboratory Name")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Lab Location Code is required.")]
        [StringLength(100, ErrorMessage = "Lab Location Code cannot exceed 100 characters.")]
        [Display(Name = "Laboratory Code")]
        public string Code { get; set; }

        [Required(ErrorMessage = "Lab Location Site is required.")]
        [StringLength(100, ErrorMessage = "Lab Location Site cannot exceed 100 characters.")]
        [Display(Name = "Laboratory Site")]
        public string Site { get; set; }

        [Required(ErrorMessage = "Lab Location Address is required.")]
        [StringLength(100, ErrorMessage = "Lab Location Address cannot exceed 100 characters.")]
        [Display(Name = "Laboratory Address")]
        public string Address { get; set; }

        [Phone(ErrorMessage = "Invalid phone number format.")]
        [StringLength(20, ErrorMessage = "Phone number cannot exceed 20 characters.")]
        [Display(Name = "Phone Number")]
        public string? PhoneNo { get; set; }

        [Phone(ErrorMessage = "Invalid Fax number format.")]
        [StringLength(20, ErrorMessage = "Fax number cannot exceed 20 characters.")]
        [Display(Name = "Fax Number")]
        public string? FaxNo { get; set; }
        public bool IsActive { get; set; } = true;
        [Display(Name = "Laboratory Logo")]
        [AllowedExtensions(new[] { ".jpg", ".jpeg", ".png" })]
        [MaxFileSize(2 * 1024 * 1024)] 
        public IFormFile? Logo { get; set; }
        public string? LogoPath { get; set; }
    }
}
