using System.Security.Claims;

namespace LIMS.Extensions
{
    public static class AvatarProfile
    {
        // Shared core logic (ONE source of truth)
        public static string BuildInitials(string? firstName, string? lastName)
        {
            if (string.IsNullOrWhiteSpace(firstName) && string.IsNullOrWhiteSpace(lastName))
                return "?";

            if (string.IsNullOrWhiteSpace(lastName))
                return firstName![0].ToString().ToUpper();

            if (string.IsNullOrWhiteSpace(firstName))
                return lastName![0].ToString().ToUpper();

            return $"{char.ToUpper(firstName[0])}{char.ToUpper(lastName[0])}";
        }

        // Avatar color (shared for both)
        public static string GetAvatarColor(string? seed)
        {
            var colors = new[]
            {
            "#1a73e8", "#e8710a", "#188038",
            "#d93025", "#9334e6", "#0097a7"
        };

            var index = Math.Abs((seed ?? "").GetHashCode()) % colors.Length;
            return colors[index];
        }

        // For logged-in user (Claims)

        public static string GetInitials(this ClaimsPrincipal user)
        {
            var firstName = user?.FindFirst("FirstName")?.Value ?? "";
            var lastName = user?.FindFirst("LastName")?.Value ?? "";

            if (string.IsNullOrWhiteSpace(firstName) && string.IsNullOrWhiteSpace(lastName))
                return "";

            if (string.IsNullOrWhiteSpace(lastName))
                return firstName[0].ToString().ToUpper();

            if (string.IsNullOrWhiteSpace(firstName))
                return lastName[0].ToString().ToUpper();

            return $"{char.ToUpper(firstName[0])}{char.ToUpper(lastName[0])}";
        }

        public static string GetAvatarColor(this ClaimsPrincipal user)
        {
            var colors = new[]
            {
                "#1a73e8", // blue
                "#e8710a", // orange
                "#188038", // green
                "#d93025", // red
                "#9334e6", // purple
                "#0097a7"  // teal
            };

            var name = user?.FindFirst("FullName")?.Value ?? "";
            var index = Math.Abs(name.GetHashCode()) % colors.Length;

            return colors[index];
        }
    }
}
