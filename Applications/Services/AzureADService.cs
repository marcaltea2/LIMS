using Applications.Interfaces;
using Domain.Entities;
using Domain.Interfaces;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Identity.Web;
using System;
using System.Collections.Generic;
using System.IdentityModel.Claims;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Applications.Services
{
    public class AzureADService : IAzureADService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly UserManager<User> _userManager;

        public AzureADService(IHttpContextAccessor httpContextAccessor,
                              UserManager<User> userManager)
        {
            _httpContextAccessor = httpContextAccessor;
            _userManager = userManager;

        }

        public async Task<string?> GetAzureAdToken()
        {
            var principal = _httpContextAccessor.HttpContext?.User;

            if (principal == null || principal.Identity?.IsAuthenticated != true)
            {
                return null;
            }

            var username = principal.FindFirst("username")?.Value
                        ?? principal.FindFirst(ClaimTypes.Email)?.Value;

            if (string.IsNullOrEmpty(username))
            {
                return null;
            }

            var user = await _userManager.Users.FirstOrDefaultAsync(u => u.UserName == username);
            if (user == null)
            {
                return null;
            }

            var loginProvider = "AzureAD";
            var tokenName = "AccessToken";
            var token = await _userManager.GetAuthenticationTokenAsync(user, loginProvider, tokenName);

            if (!string.IsNullOrEmpty(token))
            {
                return token;
            }

            return null;
        }

        public async Task<string?> GetAzureAdExternalToken()
        {
            var principal = _httpContextAccessor.HttpContext?.User;

            if (principal == null || principal.Identity?.IsAuthenticated != true)
            {
                return null;
            }

            var email = principal.FindFirst("Email")?.Value
                        ?? principal.FindFirst(ClaimTypes.Email)?.Value;

            if (string.IsNullOrEmpty(email))
            {
                return null;
            }

            var user = await _userManager.Users.FirstOrDefaultAsync(u => u.Email == email);
            if (user == null)
            {
                return null;
            }

            var loginProvider = "AzureAD";
            var tokenName = "AccessToken";
            var token = await _userManager.GetAuthenticationTokenAsync(user, loginProvider, tokenName);

            if (!string.IsNullOrEmpty(token))
            {
                return token;
            }

            return null;
        }

        public Task<bool> IsAzureAdUser()
        {
            var user = _httpContextAccessor.HttpContext?.User;

            if (user == null || user.Identity?.IsAuthenticated != true)
            {
                return Task.FromResult(false);
            }

            // Check if user is internal (which means Azure AD user)
            var isInternalClaim = user.FindFirst("IsInternal")?.Value;
            var isInternal = bool.TryParse(isInternalClaim, out var result) && result;

            return Task.FromResult(isInternal);
        }
    }
}
