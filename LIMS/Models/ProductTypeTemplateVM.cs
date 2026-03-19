using Microsoft.AspNetCore.Mvc.Rendering;

namespace LIMS.Models
{
    public class ProductTypeTemplateVM
    {
        public int ProductTypeId { get; set; }
        public int TestPropertyId { get; set; }
        public int TestPropertyCategoryId { get; set; }

        public IEnumerable<SelectListItem> ProductTypes { get; set; } = new List<SelectListItem>();
        public IEnumerable<SelectListItem> Properties { get; set; } = new List<SelectListItem>();
        public IEnumerable<SelectListItem> Categories { get; set; } = new List<SelectListItem>();
    }
}
