using Common.Constants;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Common.Helpers
{
    public static class ClaimsPrincipalExtensions
    {
        public static string? GetUserId(this ClaimsPrincipal user) =>
            user?.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        public static string? GetUserRole(this ClaimsPrincipal user)
        {
            var role = user.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Role)?.Value ?? null;

            return role;
        }

        public static string? GetFullName(this ClaimsPrincipal user) =>
            user?.FindFirst("FullName")?.Value;

        public static string? GetFirstName(this ClaimsPrincipal user) =>
            user?.FindFirst("FirstName")?.Value;

        public static string? GetLastName(this ClaimsPrincipal user) =>
            user?.FindFirst("LastName")?.Value;

        public static string? GetMiddleInitial(this ClaimsPrincipal user) =>
            user?.FindFirst("MiddleInitial")?.Value;

        public static string? GetPRCLicenseNo(this ClaimsPrincipal user) =>
            user?.FindFirst("PRCLicenseNo")?.Value;

        public static int? GetRoleId(this ClaimsPrincipal user) =>
            TryParseInt(user?.FindFirst("RoleId")?.Value);

        public static int? GetClientId(this ClaimsPrincipal user) =>
            TryParseInt(user?.FindFirst("ClientId")?.Value);

        public static int? GetLabLocationId(this ClaimsPrincipal user) =>
            TryParseInt(user?.FindFirst("LabLocationId")?.Value);

        public static string? GetEmail(this ClaimsPrincipal user) =>
            user?.FindFirst("Email")?.Value;

        public static string? GetIpAddress(this ClaimsPrincipal user, HttpContext? context)
        {
            if (context == null) return null;

            var forwardedFor = context.Request?.Headers["X-Forwarded-For"].FirstOrDefault();
            return !string.IsNullOrWhiteSpace(forwardedFor)
                ? forwardedFor.Split(',').FirstOrDefault()?.Trim()
                : context.Connection?.RemoteIpAddress?.ToString();
        }

        private static int? TryParseInt(string? value) =>
            int.TryParse(value, out var result) ? result : (int?)null;
    }
}
