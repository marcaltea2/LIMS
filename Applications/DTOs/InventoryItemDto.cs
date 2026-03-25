using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Applications.DTOs
{
    public class InventoryItemDto : BaseEntityDto
    {
        public int ItemId { get; set; }

        [Required(ErrorMessage = "Item name is required.")]
        [StringLength(100, ErrorMessage = "Item name cannot exceed 100 characters.")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Category is required.")]
        [Display(Name = "Category")]
        public int CategoryId { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "Critical level must be a non-negative number.")]
        [Display(Name = "Critical Level")]
        public int CriticalLevel { get; set; }

        public bool IsActive { get; set; } = true;

        public InventoryItemCategoryDto? InventoryItemCategory { get; set; }
    }
}
