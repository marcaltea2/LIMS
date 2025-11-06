using Domain.Entities;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Interfaces
{
    public interface IUserRepository : IRepository<User>
    {
        Task<IdentityResult> SaveUser(User user, string password);
        Task<IdentityResult> UpdateUser(User userDomain, string? password);
        Task<IEnumerable<User>> GetUsers();
        Task<User?> GetUser(int id);
        void SoftRemove(User entity);
        Task UpdateUserSealSignature(int userId, byte[]? sealBytes, byte[]? signatureBytes);
        Task<IdentityResult> UpdateUserSettings(User userDomain, string? password);
        Task<IEnumerable<User>> GetUsersByRoleName(string? roleName);
    }
}
