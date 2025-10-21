using Applications.DTOs;
using Applications.Interfaces;
using AutoMapper;
using Domain.Entities;
using Domain.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using System.Diagnostics;
using System.Security.Claims;
using SignInResult = Microsoft.AspNetCore.Identity.SignInResult;

namespace Applications.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IActivityLoggerService _activityLoggerService;

        public AuthService(IUnitOfWork unitOfWork, 
                           IActivityLoggerService activityLoggerService)
        {
            _unitOfWork = unitOfWork;
            _activityLoggerService = activityLoggerService;
        }

        public async Task<SignInResult> Login(string username, string password) 
        { 
            var result = await _unitOfWork.Auth.Login(username, password);

            if (result.Succeeded)
            {
                await _activityLoggerService.LogInfoAsync("Auth/Login", $"User {username} logged in successfully.");
            }
            else
            {
                await _activityLoggerService.LogInfoAsync("Auth/Login", $"Failed login attempt for user: {username}. {(result.IsLockedOut ? "User is locked out" : "Incorrect password or user not found")}.");
            }

            return result;
        }

        public async Task<bool> SignInAzureUser(ClaimsPrincipal azurePrincipal, HttpContext httpContext, string? accessToken = null)
        {
            var result = await _unitOfWork.Auth.SignInAzureUser(azurePrincipal, httpContext);

            var username = azurePrincipal?.FindFirst("preferred_username")?.Value
                               ?? azurePrincipal?.FindFirst(ClaimTypes.Email)?.Value;

            if (string.IsNullOrEmpty(username))
                return false;

            if (!string.IsNullOrEmpty(accessToken))
            {
                var user = await _unitOfWork.User
                    .Get(u => u.UserName == username);

                if (user != null)
                {
                    await _unitOfWork.Auth.StoreAzureToken(user, accessToken);
                }
            }

            if (result)
            {
                await _activityLoggerService.LogInfoAsync("Auth/Login", $"User {username} successfully logged in via Azure.");
            }
            else
            {
                await _activityLoggerService.LogInfoAsync("Auth/AzureLogin", $"User {username} failed to log in via Azure.");
            }

            return result;
        }

        public async Task Logout(HttpContext httpContext)
        {
            await _activityLoggerService.LogInfoAsync("Auth/Logout", "User logout");

            await _unitOfWork.Auth.Logout(httpContext);
        }
    }
}
