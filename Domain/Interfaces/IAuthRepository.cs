using Domain.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Interfaces
{
    public interface IAuthRepository
    {
        Task<SignInResult> Login(string username, string password);
        Task<bool> SignInAzureUser(ClaimsPrincipal azurePrincipal, HttpContext httpContext);
        Task Logout(HttpContext httpContext);
        Task StoreAzureToken(User user, string token);
    }
}
