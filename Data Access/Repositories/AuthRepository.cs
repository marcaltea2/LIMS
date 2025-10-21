using Data_Access.DbContext;
using Domain.Entities;
using Domain.Interfaces;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Diagnostics;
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
        private readonly ApplicationDbContext _db;

        public AuthRepository(SignInManager<User> signInManager, UserManager<User> userManager, ApplicationDbContext db)
        {
            _signInManager = signInManager;
            _userManager = userManager;
            _db = db;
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

            var user = await _userManager.Users
                .AsNoTracking()
                .Select(u => new User
                {
                    Id = u.Id,
                    UserName = u.UserName,
                    NormalizedUserName = u.NormalizedUserName,
                    Email = u.Email,
                    NormalizedEmail = u.NormalizedEmail,
                    EmailConfirmed = u.EmailConfirmed,
                    PasswordHash = u.PasswordHash,
                    SecurityStamp = u.SecurityStamp,
                    ConcurrencyStamp = u.ConcurrencyStamp,
                    PhoneNumber = u.PhoneNumber,
                    PhoneNumberConfirmed = u.PhoneNumberConfirmed,
                    TwoFactorEnabled = u.TwoFactorEnabled,
                    LockoutEnd = u.LockoutEnd,
                    LockoutEnabled = u.LockoutEnabled,
                    AccessFailedCount = u.AccessFailedCount,

                    // Custom User fields
                    FirstName = u.FirstName,
                    MiddleInitial = u.MiddleInitial,
                    LastName = u.LastName,
                    PRCLicenseNo = u.PRCLicenseNo,
                    ClientId = u.ClientId,
                    RoleId = u.RoleId,
                    LabLocationId = u.LabLocationId,
                    IsInternal = u.IsInternal,
                    IsActive = u.IsActive
                })
                .FirstOrDefaultAsync(u => u.UserName == username);
        
            if (user?.IsActive != true)
            {
                return false;
            }

            // Store Azure token
            var token = azurePrincipal.FindFirst("access_token")?.Value;
        
            if (!string.IsNullOrEmpty(token))
            {
                await _userManager.SetAuthenticationTokenAsync(user, "AzureAD", "AccessToken", token);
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

        //public async Task StoreAzureToken(User user, string token)
        //{
        //    var loginProvider = "AzureAD";
        //    var tokenName = "AccessToken";

        //    await _userManager.RemoveAuthenticationTokenAsync(user, loginProvider, tokenName);

        //    var result = await _userManager.SetAuthenticationTokenAsync(user, loginProvider, tokenName, token);

        //    if (!result.Succeeded)
        //    {
        //        throw new Exception($"Failed to store token: {string.Join(", ", result.Errors.Select(e => e.Description))}");
        //    }
        //}

        public async Task StoreAzureToken(User user, string token)
        {
            var loginProvider = "AzureAD";
            var tokenName = "AccessToken";

            try
            {
                await _db.Database.ExecuteSqlRawAsync(
                    "EXEC sp_UpsertUserAuthenticationToken @UserId, @LoginProvider, @TokenName, @TokenValue",
                    new SqlParameter("@UserId", user.Id),
                    new SqlParameter("@LoginProvider", loginProvider),
                    new SqlParameter("@TokenName", tokenName),
                    new SqlParameter("@TokenValue", token)
                );
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to store token: {ex.Message}", ex);
            }
        }
    }
}
