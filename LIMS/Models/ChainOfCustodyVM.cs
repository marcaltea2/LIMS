using Applications.DTOs;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace LIMS.Models
{
    public class ChainOfCustodyVM
    {
        public ChainOfCustodyDto? ChainOfCustody { get; set; }
        public IEnumerable<SelectListItem>? ProductList { get; set; } = new List<SelectListItem>();
        public IEnumerable<SelectListItem>? ProductTypeList { get; set; } = new List<SelectListItem>();
        public IEnumerable<SelectListItem>? TestPropertyCategoryList { get; set; } = new List<SelectListItem>();
        public IEnumerable<SelectListItem>? UnitOfMeasureList { get; set; } = new List<SelectListItem>();
    }
}
