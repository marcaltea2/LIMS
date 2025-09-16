using Applications.Interfaces;
using Common.Helpers;
using Domain.Interfaces;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Applications.Services
{
    public class ActivityLoggerService : IActivityLoggerService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public ActivityLoggerService(IUnitOfWork unitOfWork, IHttpContextAccessor httpContextAccessor)
        {
            _unitOfWork = unitOfWork;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task LogInfoAsync(string action, string message) 
        {
            var context = _httpContextAccessor.HttpContext;
            var ipAddress = _httpContextAccessor.HttpContext?.User.GetIpAddress(context) ?? "Unknown IP";
            var userIdStr = _httpContextAccessor.HttpContext?.User.GetUserId();
            int? userId = int.TryParse(userIdStr, out var id) ? id : null;

            await _unitOfWork.ActivityLogger.LogInfoAsync(action, message, userId, ipAddress);
        }

        public async Task LogErrorAsync(Guid logId, string action, Exception ex)
        {
            var context = _httpContextAccessor.HttpContext;
            var ipAddress = _httpContextAccessor.HttpContext?.User.GetIpAddress(context) ?? "Unknown IP";
            var userIdStr = _httpContextAccessor.HttpContext?.User.GetUserId();
            int? userId = int.TryParse(userIdStr, out var id) ? id : null;

            await _unitOfWork.ActivityLogger.LogErrorAsync(logId, action, ex, userId, ipAddress);
        }
    }
}
