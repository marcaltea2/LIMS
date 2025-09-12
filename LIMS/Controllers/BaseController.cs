using Microsoft.AspNetCore.Mvc;

namespace LIMS.Controllers
{
    public class BaseController : Controller
    {
        protected JsonResult ValidationErrorResponse()
        {
            var errors = ModelState.Values
                .SelectMany(v => v.Errors)
                .Select(e => e.ErrorMessage)
                .ToList();

            return Json(new
            {
                success = false,
                message = string.Join("\n", errors)
            });
        }
    }
}
