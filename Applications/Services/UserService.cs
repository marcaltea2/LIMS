using Applications.DTOs;
using Applications.Interfaces;
using AutoMapper;
using Common.Constants;
using Domain.Entities;
using Domain.Interfaces;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Applications.Services
{
    public class UserService : IUserService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IActivityLoggerService _activityLoggerService;

        public UserService(IUnitOfWork unitOfWork, IMapper mapper, IActivityLoggerService activityLoggerService)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _activityLoggerService = activityLoggerService;
        }

        public async Task<(bool Success, string Message, UserDto? User)> Save(UserDto dto)
        {
            if (dto.IsInternal)
            {
                dto.Username = dto.Username.EndsWith(Domains.PETRON_DOMAIN) ? dto.Username.ToLower() : dto.Username.ToLower() + Domains.PETRON_DOMAIN;
                dto.Password = Globals.DEFAULT_PASSWORD;
            }

            var existingUser = await _unitOfWork.User.Get(u => u.UserName == dto.Username && u.IsActive);
            if (existingUser != null)
            {
                var status = existingUser.IsActive ? "" : ", but inactive";
                return (false, $"Username already exists{status}. Please enter a different username", null);
            }

            var user = _mapper.Map<User>(dto);

            var result = await _unitOfWork.User.SaveUser(user, dto.Password!);

            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                return (false, $"Failed to create user: {errors}", dto);
            }

            await _activityLoggerService.LogInfoAsync("User/Save", $"User {dto.Username} has been created.");           

            var savedUser = await _unitOfWork.User.Get(u => u.UserName == dto.Username, includeProperties:"Role,LabLocation,Client");
            var userDto = _mapper.Map<UserDto>(savedUser);

            return (true, "User has been saved successfully.", userDto);
        }

        public async Task<(bool Success, string Message, UserDto? User)> Update(UserDto dto)
        {
            if (dto.IsInternal)
            {
                dto.Username = dto.Username.EndsWith(Domains.PETRON_DOMAIN) ? dto.Username.ToLower() : dto.Username.ToLower() + Domains.PETRON_DOMAIN;
                dto.Password = Globals.DEFAULT_PASSWORD;
            }

            var existingUser = await _unitOfWork.User.Get(u => u.UserName == dto.Username && u.IsActive);

            if (existingUser != null && existingUser.Id != dto.id)
            {
                var status = existingUser.IsActive ? "" : ", but inactive";
                return (false, $"Username already exists{status}. Please enter a different username", null);
            }

            var user = _mapper.Map<User>(dto);

            await _unitOfWork.User.UpdateUser(user, dto.Password);

            await _unitOfWork.Save();

            await _activityLoggerService.LogInfoAsync("User/Updated", $"User {dto.Username} has been updated.");
           
            var updatedUser = await _unitOfWork.User.Get(u => u.Id == dto.id, includeProperties: "Role,LabLocation,Client");
            var userDto = _mapper.Map<UserDto>(updatedUser);

            return (true, "User has been updated successfully.", userDto);
        }

        public async Task<(bool Success, string Message, UserDto? User)> UpdateSettings(UserDto dto)
        {
            if (dto.IsInternal)
            {
                dto.Username = dto.Username.EndsWith(Domains.PETRON_DOMAIN) ? dto.Username.ToLower() : dto.Username.ToLower() + Domains.PETRON_DOMAIN;
                dto.Password = Globals.DEFAULT_PASSWORD;
            }

            var existingUser = await _unitOfWork.User.Get(u => u.UserName == dto.Username && u.IsActive);

            if (existingUser != null && existingUser.Id != dto.id)
            {
                var status = existingUser.IsActive ? "" : ", but inactive";
                return (false, $"Username already exists{status}. Please enter a different username", null);
            }

            var user = _mapper.Map<User>(dto);

            await _unitOfWork.User.UpdateUserSettings(user, dto.Password);

            await _unitOfWork.Save();

            await _activityLoggerService.LogInfoAsync("User/Updated", $"User {dto.Username} has been updated.");

            var updatedUser = await _unitOfWork.User.Get(u => u.Id == dto.id, includeProperties: "Role,LabLocation,Client");
            var userDto = _mapper.Map<UserDto>(updatedUser);

            return (true, "User has been updated successfully.", userDto);
        }

        public async Task<(bool Success, string Message)> Delete(int id)
        {
            var existingUser = await _unitOfWork.User.Get(u => u.Id == id);

            if (existingUser == null)
            {
                return (false, "User not found");
            }

            _unitOfWork.User.SoftRemove(existingUser);

            await _unitOfWork.Save();

            await _activityLoggerService.LogInfoAsync("User/Delete", $"User {existingUser.UserName} has been deleted.");

            return (true, "User deleted successfully.");
        }

        public async Task<IEnumerable<UserDto>?> GetUsers()
        {
            var users = await _unitOfWork.User.GetUsers();

            if (users == null)
            {
                return null;
            }
            return _mapper.Map<IEnumerable<UserDto>>(users);
        }

        public async Task<UserDto?> GetUser(int id)
        {
            var user = await _unitOfWork.User.GetUser(id);

            if (user == null)
            {
                return null;
            }
            return _mapper.Map<UserDto>(user);
        }

        public async Task UpdateUserSealSignature(int userId, IFormFile? PRCSeal, IFormFile? ESignature)
        {
            byte[]? sealBytes = null;
            byte[]? signatureBytes = null;

            if (PRCSeal != null && PRCSeal.Length > 0)
            {
                using var ms = new MemoryStream();
                await PRCSeal.CopyToAsync(ms);
                sealBytes = ms.ToArray();
            }

            if (ESignature != null && ESignature.Length > 0)
            {
                using var ms = new MemoryStream();
                await ESignature.CopyToAsync(ms);
                signatureBytes = ms.ToArray();
            }

            await _unitOfWork.User.UpdateUserSealSignature(userId, sealBytes, signatureBytes);
            await _unitOfWork.Save();
        }
    }
}
