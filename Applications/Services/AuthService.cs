using Applications.DTOs;
using Applications.Interfaces;
using AutoMapper;
using Domain.Interfaces;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;
using SignInResult = Microsoft.AspNetCore.Identity.SignInResult;

namespace Applications.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IAuthRepository _authRepository;
        private readonly IAuditLogService _auditLogService;

        public AuthService(IUnitOfWork unitOfWork, IAuditLogService auditLogService)
        {
            _authRepository = unitOfWork.Auth;
            _auditLogService = auditLogService;
        }

        public async Task<SignInResult> Login(string username, string password) 
        { 
            var result = await _authRepository.Login(username, password);

            if (result.Succeeded) 
            {
                await _auditLogService.SaveLog(new LogDto
                {
                    Action = "Login",
                    Remarks = $"User {username} successfully logged in."
                });
            }
            else 
                {
                await _auditLogService.SaveLog(new LogDto
                {
                    Action = "Login",
                    Remarks = $"Failed login attempt for user: {username}. {(result.IsLockedOut ? "User is locked out" : "Incorrect password or user not found")}."
                });
            }

            return result;
        }

        public async Task<bool> SignInAzureUser(ClaimsPrincipal azurePrincipal, HttpContext httpContext)
        {
            var result = await _authRepository.SignInAzureUser(azurePrincipal, httpContext);

            var username = azurePrincipal?.FindFirst("preferred_username")?.Value
                               ?? azurePrincipal?.FindFirst(ClaimTypes.Email)?.Value;

            if (result)
            {
                await _auditLogService.SaveLog(new LogDto
                {
                    Action = "Azure Login",
                    Remarks = $"User {username} successfully logged in via Azure."
                });
            }
            else
            {
                await _auditLogService.SaveLog(new LogDto
                {
                    Action = "Azure Login",
                    Remarks = $"User {username} failed to log in via Azure."
                });
            }
            return result;
        }

        public async Task Logout(HttpContext httpContext)
        {
            await _auditLogService.SaveLog(new LogDto
            {
                Action = "Logout",
                Remarks = "User logout"
            });

            await _authRepository.Logout(httpContext);
        }
    }
}
