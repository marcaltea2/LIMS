using Common.Helpers.Models;
using Dapper;
using Data_Access.DbContext;
using Domain.Entities;
using Domain.Interfaces;
using iText.Commons.Actions.Contexts;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlTypes;
using System.Linq;
using System.Runtime.Intrinsics.X86;
using System.Text;
using System.Threading.Tasks;

namespace Data_Access.Repositories
{
    public class UserRepository : Repository<User>, IUserRepository
    {
        private readonly ApplicationDbContext _db;

        private readonly UserManager<User> _userManager;
        private readonly RoleManager<Role> _roleManager;
        private readonly string _connectionString;

        public UserRepository(ApplicationDbContext db, 
                              UserManager<User> userManager,
                              RoleManager<Role> roleManager,
                              IConfiguration config) : base(db)
        {
            _db = db;
            _userManager = userManager;
            _roleManager = roleManager;
            _connectionString = config.GetConnectionString("ConnString")
               ?? throw new InvalidOperationException("Connection string 'Default Connection' not found.");
        }

        public async Task<IdentityResult> SaveUser(User user, string password)
        {
            var result = await _userManager.CreateAsync(user, password);

            if (result.Succeeded)
            {
                var role = await _roleManager.FindByIdAsync(user.RoleId.ToString());
                if (role != null)
                {
                    await _userManager.AddToRoleAsync(user, role.Name!);
                }
            }

            return result;
        }

        public async Task<IdentityResult> UpdateUser(User userDomain, string? password)
        {
            var user = await _userManager.FindByIdAsync(userDomain.Id.ToString());
            if (user == null)
            {
                return IdentityResult.Failed(new IdentityError
                {
                    Code = "UserNotFound",
                    Description = "User not found."
                });
            }

            user.FirstName = userDomain.FirstName;
            user.MiddleInitial = userDomain.MiddleInitial;
            user.LastName = userDomain.LastName;
            user.Email = userDomain.Email;
            user.PRCLicenseNo = userDomain.PRCLicenseNo;
            user.ClientId = userDomain.ClientId;
            user.LabLocationId = userDomain.LabLocationId;
            user.UserName = userDomain.UserName;
            user.NormalizedUserName = userDomain.UserName?.ToUpper();
            user.NormalizedEmail = userDomain.Email?.ToUpper();
            user.RoleId = userDomain.RoleId;

            // Handle password reset if external
            if (!userDomain.IsInternal && !string.IsNullOrWhiteSpace(password))
            {
                var token = await _userManager.GeneratePasswordResetTokenAsync(user);
                var passResult = await _userManager.ResetPasswordAsync(user, token, password);

                if (!passResult.Succeeded)
                    return passResult;
            }

            // Update role if changed
            var currentRoles = await _userManager.GetRolesAsync(user);
            var newRole = await _roleManager.FindByIdAsync(userDomain.RoleId.ToString());

            if (newRole == null)
            {
                return IdentityResult.Failed(new IdentityError
                {
                    Code = "RoleNotFound",
                    Description = "Role not found."
                });
            }

            if (!currentRoles.Contains(newRole.Name))
            {
                // Remove from old roles
                if (currentRoles.Any())
                {
                    var removeResult = await _userManager.RemoveFromRolesAsync(user, currentRoles);
                    if (!removeResult.Succeeded)
                        return removeResult;
                }

                // Add to new role
                var addResult = await _userManager.AddToRoleAsync(user, newRole.Name);
                if (!addResult.Succeeded)
                    return addResult;
            }

            // Update user fields
            return await _userManager.UpdateAsync(user);
        }

        public async Task<IdentityResult> UpdateUserSettings(User userDomain, string? password)
        {
            var user = await _userManager.FindByIdAsync(userDomain.Id.ToString());
            if (user == null)
            {
                return IdentityResult.Failed(new IdentityError
                {
                    Code = "UserNotFound",
                    Description = "User not found."
                });
            }

            user.FirstName = userDomain.FirstName;
            user.MiddleInitial = userDomain.MiddleInitial;
            user.LastName = userDomain.LastName;
            user.Email = userDomain.Email;
            user.PRCLicenseNo = userDomain.PRCLicenseNo;
            user.ClientId = userDomain.ClientId;
            user.LabLocationId = userDomain.LabLocationId;
            user.UserName = userDomain.UserName;
            user.NormalizedUserName = userDomain.UserName?.ToUpper();
            user.NormalizedEmail = userDomain.Email?.ToUpper();
            user.RoleId = userDomain.RoleId;
            user.PRCSealImage = userDomain.PRCSealImage;
            user.ESignature = userDomain.ESignature;

            // Handle password reset if external
            if (!userDomain.IsInternal && !string.IsNullOrWhiteSpace(password))
            {
                var token = await _userManager.GeneratePasswordResetTokenAsync(user);
                var passResult = await _userManager.ResetPasswordAsync(user, token, password);

                if (!passResult.Succeeded)
                    return passResult;
            }

            // Update user fields
            return await _userManager.UpdateAsync(user);
        }

        public async Task<IEnumerable<User>> GetUsers()
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                var users = await connection.QueryAsync<User, Client, Role, LabLocation, User>(
                    "sp_GetActiveUsers",
                    (user, client, role, lab) =>
                    {
                        user.Client = client;
                        user.Role = role;
                        user.LabLocation = lab;
                        return user;
                    },
                    commandType: CommandType.StoredProcedure,
                    splitOn: "ClientId,RoleId,LabLocationId"
                );

                return users;
            }
        }

        public async Task<User?> GetUser(int id)
        {
            return await _userManager.Users.Where(u => u.IsActive && u.Id == id)
                .Include("Role")
                .Include("LabLocation")
                .Include("Client").FirstOrDefaultAsync();
        }

        public void SoftRemove(User entity)
        {
            entity.IsActive = false;

            _db.Entry(entity).Property(u => u.IsActive).IsModified = true;
        }

        public async Task UpdateUserSealSignature(int userId, byte[]? sealBytes, byte[]? signatureBytes)
        {
            var user = await _db.Users.FindAsync(userId);
            if (user == null) throw new InvalidOperationException("User not found");

            if (sealBytes != null)
                user.PRCSealImage = sealBytes;

            if (signatureBytes != null)
                user.ESignature = signatureBytes;

            _db.Users.Update(user);
        }

        public async Task<IEnumerable<User>> GetUsersByRoleName(string? roleName)
        {
            var roleParam = new SqlParameter("@RoleName", SqlDbType.NVarChar, 100)
            {
                Value = (object?)roleName ?? DBNull.Value
            };

            var result = await _db.Set<User>()
                .FromSqlRaw("EXEC [dbo].[GetUsersByRoleName] @RoleName", roleParam)
                .ToListAsync();

            return result;
        }
    }
}
