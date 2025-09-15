using Microsoft.AspNetCore.Mvc;

namespace LIMS.Controllers
{
    public class InventoryItemController : BaseController
    {
        private readonly ILogger<InventoryItemController> _logger;
        public IActionResult Index()
        {
            return View();
        }
    }
}
