using Microsoft.AspNetCore.Http;
using System.Security.Claims;
using Microsoft.AspNetCore.Identity;


namespace Applications.Interfaces
{
    public interface IAuthService
    {
        Task<SignInResult> Login(string username, string password);
        Task<bool> SignInAzureUser(ClaimsPrincipal azurePrincipal, HttpContext httpContext, string? accessToken = null);
        Task Logout(HttpContext httpContext);
    }
}
