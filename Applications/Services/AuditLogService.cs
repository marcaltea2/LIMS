using Applications.DTOs;
using Applications.Interfaces;
using AutoMapper;
using Common.Helpers;
using Domain.Entities;
using Domain.Interfaces;
using Microsoft.AspNetCore.Http;


namespace Applications.Services
{
    public class AuditLogService : IAuditLogService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public AuditLogService(IUnitOfWork unitOfWork, IMapper mapper, IHttpContextAccessor httpContextAccessor)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task SaveLog(LogDto dto)
        {
            var context = _httpContextAccessor.HttpContext;
            var ipAddress = _httpContextAccessor.HttpContext?.User.GetIpAddress(context) ?? "Unknown IP";
            var userIdStr = _httpContextAccessor.HttpContext?.User.GetUserId();

            int? userId = int.TryParse(userIdStr, out var id) ? id : null;

            dto.UserId = userId;
            dto.IPAddress = ipAddress;
            dto.IsError = !String.IsNullOrEmpty(dto.ErrorMessage);

            if(dto.LogId == Guid.Empty)
            {
                dto.LogId = Guid.NewGuid();
            }

            var log = _mapper.Map<Log>(dto);
            _unitOfWork.Log.Add(log);

            await _unitOfWork.Save();
        }
    }
}
