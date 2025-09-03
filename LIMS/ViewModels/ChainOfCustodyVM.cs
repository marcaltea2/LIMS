using Applications.DTOs;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace LIMS.ViewModels
{
    public class ChainOfCustodyVM
    {
        public ChainOfCustodyDto? ChainOfCustody { get; set; }
        public IEnumerable<SelectListItem>? ProductList { get; set; } = new List<SelectListItem>();
    }
}
