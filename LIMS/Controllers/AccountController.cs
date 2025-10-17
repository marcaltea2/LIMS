using Applications.DTOs;
using Applications.Interfaces;
using Common.Helpers;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace LIMS.Controllers
{
    public class AccountController : BaseController
    {
        private readonly IAuthService _authService;
        private readonly IActivityLoggerService _activityLoggerService;

        public AccountController(IAuthService authService, IActivityLoggerService activityLoggerService)
        {
            _authService = authService;
            _activityLoggerService = activityLoggerService;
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
                return ValidationErrorResponse();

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
        public IActionResult AzureLogin(string? returnUrl = null)
        {
            returnUrl ??= $"{Request.PathBase}/";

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
