using Applications.DTOs;
using Applications.Interfaces;
using AutoMapper;
using Common.Constants;
using Domain.Entities;
using Domain.Interfaces;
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
        private readonly IUserRepository _userRepository;
        private readonly IAuditLogService _auditLogService;

        public UserService(IUnitOfWork unitOfWork, IMapper mapper, IAuditLogService auditLogService)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _userRepository = unitOfWork.User;
            _auditLogService = auditLogService;
        }

        public async Task<(bool Success, string Message, UserDto? User)> Save(UserDto dto)
        {
            if (dto.IsInternal)
            {
                dto.Username = dto.Username.EndsWith(Domains.PETRON_DOMAIN) ? dto.Username.ToLower() : dto.Username.ToLower() + Domains.PETRON_DOMAIN;
                dto.Password = Globals.DEFAULT_PASSWORD;
            }

            var existingUser = await _userRepository.Get(u => u.UserName == dto.Username && u.IsActive);
            if (existingUser != null)
            {
                var status = existingUser.IsActive ? "" : ", but inactive";
                return (false, $"Username already exists{status}. Please enter a different username", null);
            }

            var user = _mapper.Map<User>(dto);

            var result = await _userRepository.SaveUser(user, dto.Password!);

            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                return (false, $"Failed to create user: {errors}", dto);
            }

            await _auditLogService.SaveLog(new LogDto
            {
                Action = "User Save",
                Remarks = $"User {dto.Username} has been created."
            });

            var savedUser = await _userRepository.Get(u => u.UserName == dto.Username, includeProperties:"Role,LabLocation,Client");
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

            var existingUser = await _userRepository.Get(u => u.UserName == dto.Username && u.IsActive);

            if (existingUser != null && existingUser.Id != dto.id)
            {
                var status = existingUser.IsActive ? "" : ", but inactive";
                return (false, $"Username already exists{status}. Please enter a different username", null);
            }

            var user = _mapper.Map<User>(dto);

            await _userRepository.UpdateUser(user, dto.Password);

            await _unitOfWork.Save();

            await _auditLogService.SaveLog(new LogDto
            {
                Action = "User Update",
                Remarks = $"User {dto.Username} has been updated."
            });

            var updatedUser = await _userRepository.Get(u => u.Id == dto.id, includeProperties: "Role,LabLocation,Client");
            var userDto = _mapper.Map<UserDto>(updatedUser);

            return (true, "User has been updated successfully.", userDto);
        }

        public async Task<(bool Success, string Message)> Delete(int id)
        {
            var existingUser = await _userRepository.Get(u => u.Id == id);

            if (existingUser == null)
            {
                return (false, "User not found");
            }

            _userRepository.SoftRemove(existingUser);

            await _unitOfWork.Save();

            await _auditLogService.SaveLog(new LogDto
            {
                Action = "User Delete",
                Remarks = $"User {existingUser.UserName} has been deleted."
            });

            return (true, "User deleted successfully.");
        }

        public async Task<IEnumerable<UserDto>?> GetUsers()
        {
            var users = await _userRepository.GetUsers();

            if (users == null)
            {
                return null;
            }
            return _mapper.Map<IEnumerable<UserDto>>(users);
        }

        public async Task<UserDto?> GetUser(int id)
        {
            var user = await _userRepository.GetUser(id);

            if (user == null)
            {
                return null;
            }
            return _mapper.Map<UserDto>(user);
        }
    }
}
