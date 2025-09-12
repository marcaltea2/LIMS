using Applications.DTOs;
using Applications.Interfaces;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace LIMS.Controllers
{
    public class AccountController : Controller
    {
        private readonly IAuthService _authService;

        public AccountController(IAuthService authService)
        {
            _authService = authService;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Login()
        {
            return View(new LoginDto());
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginDto dto)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState
                .Where(x => x.Value.Errors.Count > 0)
                .ToDictionary(
                    kvp => kvp.Key,
                    kvp => kvp.Value.Errors.Select(e => e.ErrorMessage).ToArray()
                );

                return Json(new
                {
                    success = false,
                    message = "Validation failed. Please fix the errors below.",
                    errors
                });
            }
               
            var result = await _authService.Login(dto.Username, dto.Password);

            if (!result.Succeeded)
            {
                return Json(new
                {
                    success = false,
                    message = "Invalid username or password."
                });
            }

            return Json(new
            {
                success = true,
                message = "",
                redirectUrl = Url.Action("Index", "Dashboard")
            });
        }

        [HttpPost]
        public IActionResult AzureLogin(string returnUrl = "/")
        {
            return Challenge(
                new AuthenticationProperties { RedirectUri = returnUrl },
                OpenIdConnectDefaults.AuthenticationScheme);
        }

        public async Task<IActionResult> Logout()
        {
            await _authService.Logout(HttpContext);
            return RedirectToAction("Login");
        }

       
    }
}
