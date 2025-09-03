using Domain.Entities;
using Domain.Interfaces;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Data_Access.Repositories
{
    public class AuthRepository : IAuthRepository
    {
        private readonly SignInManager<User> _signInManager;
        private readonly UserManager<User> _userManager;

        public AuthRepository(SignInManager<User> signInManager, UserManager<User> userManager)
        {
            _signInManager = signInManager;
            _userManager = userManager;
        }

        public async Task<SignInResult> Login(string username, string password)
        {
            var user = await _userManager.FindByNameAsync(username);

            if (user == null || user.IsInternal || user.IsActive != true)
                return SignInResult.Failed;

            var isPasswordValid = await _userManager.CheckPasswordAsync(user, password);
            if (!isPasswordValid)
                return SignInResult.Failed;

            await SignInUserAsync(user, _signInManager.Context);
            return SignInResult.Success;
        }

        public async Task<bool> SignInAzureUser(ClaimsPrincipal azurePrincipal, HttpContext httpContext)
        {
            var username = azurePrincipal?.FindFirst("preferred_username")?.Value
                            ?? azurePrincipal?.FindFirst(ClaimTypes.Email)?.Value;

            if (string.IsNullOrEmpty(username))
            {
                return false;
            }

            var user = await _userManager.Users.FirstOrDefaultAsync(u => u.UserName == username);

            if (user?.IsActive != true)
            {
                return false;
            }

            await SignInUserAsync(user, httpContext);

            return true;
        }

        public async Task Logout(HttpContext httpContext)
        {
            await _signInManager.SignOutAsync();

            await httpContext.SignOutAsync(IdentityConstants.ApplicationScheme);
            await httpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);

            await httpContext.SignOutAsync(OpenIdConnectDefaults.AuthenticationScheme,
                    new AuthenticationProperties { RedirectUri = "/Account/Login" });
        }

        private async Task SignInUserAsync(User user, HttpContext httpContext)
        {
            await _signInManager.SignOutAsync();
            await _signInManager.SignInAsync(user, isPersistent: false);
        }
    }
}
