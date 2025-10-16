using Applications.DTOs;
using Domain.Entities;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Applications.Interfaces
{
    public interface IUserService
    {
        Task<(bool Success, string Message, UserDto? User)> Save(UserDto dto);

        Task<(bool Success, string Message, UserDto? User)> Update(UserDto dto);

        Task<(bool Success, string Message)> Delete(int id);

        Task<IEnumerable<UserDto>?> GetUsers();

        Task<UserDto?> GetUser(int id);

        Task UpdateUserSealSignature(int userId, IFormFile? PRCSeal, IFormFile? ESignature);
        Task<(bool Success, string Message, UserDto? User)> UpdateSettings(UserDto dto);
    }
}
