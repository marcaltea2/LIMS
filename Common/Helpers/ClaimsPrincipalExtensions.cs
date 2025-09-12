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

        public static UserRoleEnum? GetUserRole(this ClaimsPrincipal user)
        {
            var role = user.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Role)?.Value;

            if (Enum.TryParse<UserRoleEnum>(role, ignoreCase: true, out var parsedRole))
            {
                return parsedRole;
            }

            return null;
        }

        public static string? GetFullName(this ClaimsPrincipal user) =>
            user?.FindFirst("FullName")?.Value;

        public static string? GetPRCLicenseNo(this ClaimsPrincipal user) =>
            user?.FindFirst("PRCLicenseNo")?.Value;

        public static int? GetRoleId(this ClaimsPrincipal user) =>
            TryParseInt(user?.FindFirst("RoleId")?.Value);

        public static int? GetClientId(this ClaimsPrincipal user) =>
            TryParseInt(user?.FindFirst("ClientId")?.Value);

        public static int? GetLabLocationId(this ClaimsPrincipal user) =>
            TryParseInt(user?.FindFirst("LabLocationId")?.Value);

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
