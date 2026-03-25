using Domain.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Applications.DTOs
{
    public class ProductTypeDto : BaseEntityDto
    {
        public int ProductTypeId { get; set; }


        [Required(ErrorMessage = "Product Type Name is required.")]
        [StringLength(50, ErrorMessage = "Product Name cannot exceed 50 characters.")]
        [Display(Name = "Product Type Name")]
        public string ProductTypeName { get; set; }

        [Required(ErrorMessage = "Product Code is required.")]
        [StringLength(50, ErrorMessage = "Product Type Code cannot exceed 50 characters.")]
        [Display(Name = "Product Type Code")]
        public string ProductTypeCode { get; set; }
        public bool isActive { get; set; } = true;

        public ICollection<ProductTypeTemplateDto>? ProductTypeTemplates { get; set; }
    }
}
