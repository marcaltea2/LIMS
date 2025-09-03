using Microsoft.AspNetCore.Mvc;

namespace LIMS.Controllers
{
    public class ErrorController : Controller
    {
        public IActionResult Index(string errorId, string message)
        {
            ViewData["ErrorId"] = errorId;
            ViewData["Message"] = message;
            return View();
        }

        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}
