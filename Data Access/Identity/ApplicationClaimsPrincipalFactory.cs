using Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Data_Access.Identity
{
    public class ApplicationClaimsPrincipalFactory : UserClaimsPrincipalFactory<User, Role>
    {
        public ApplicationClaimsPrincipalFactory(
            UserManager<User> userManager,
            RoleManager<Role> roleManager,
            IOptions<IdentityOptions> optionsAccessor)
            : base(userManager, roleManager, optionsAccessor) { }

        protected override async Task<ClaimsIdentity> GenerateClaimsAsync(User user)
        {
            var identity = await base.GenerateClaimsAsync(user);

            var roles = await UserManager.GetRolesAsync(user);
            foreach (var roleName in roles)
            {
                var role = await RoleManager.FindByNameAsync(roleName);
                if (role != null)
                {
                    var roleClaims = await RoleManager.GetClaimsAsync(role);
                    foreach (var claim in roleClaims)
                    {
                        identity.AddClaim(claim);
                    }
                }
            }

            identity.AddClaim(new Claim("username", user.UserName!));
            identity.AddClaim(new Claim("FullName", $"{user.LastName}, {user.FirstName} {user.MiddleInitial?.ToUpper()}"));
            identity.AddClaim(new Claim("FirstName", user.FirstName));
            identity.AddClaim(new Claim("MiddleInitial", user.MiddleInitial ?? ""));
            identity.AddClaim(new Claim("LastName", user.LastName));
            identity.AddClaim(new Claim("PRCLicenseNo", user.PRCLicenseNo ?? ""));
            identity.AddClaim(new Claim("RoleId", user.RoleId.ToString()));
            identity.AddClaim(new Claim("ClientId", user.ClientId?.ToString() ?? ""));
            identity.AddClaim(new Claim("LabLocationId", user.LabLocationId.ToString() ?? ""));
            identity.AddClaim(new Claim("IsInternal", user.IsInternal.ToString()));
            identity.AddClaim(new Claim("Email", user.Email ?? string.Empty));

            //if (user.IsInternal)
            //{
            //    identity.AddClaim(new Claim("Email", user.Email ?? string.Empty));
            //}
            //else
            //{
            //    var adminUsers = await UserManager.GetUsersInRoleAsync("Admin");
            //    var adminUser = adminUsers.FirstOrDefault();

            //    if (adminUser != null)
            //    {
            //        identity.AddClaim(new Claim("Email", adminUser.Email ?? string.Empty));
            //    }
            //    else
            //    {
            //        identity.AddClaim(new Claim("Email", string.Empty));
            //    }
            //}

            return identity;
        }
    }
}
