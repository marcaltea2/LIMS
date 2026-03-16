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
    public class SampleHistoryLoggerService : ISampleHistoryLoggerService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public SampleHistoryLoggerService(IUnitOfWork unitOfWork, IHttpContextAccessor httpContextAccessor)
        {
            _unitOfWork = unitOfWork;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task LogSampleHistory(string action, string message, Guid sampleId, int? labTestId)
        {
            var context = _httpContextAccessor.HttpContext;
            var userId = int.Parse(_httpContextAccessor.HttpContext?.User.GetUserId() ?? "0");
            var roleId = _httpContextAccessor.HttpContext?.User.GetRoleId() ?? 0;

            await _unitOfWork.SampleHistory.LogSampleHistory(action, message, userId, roleId, sampleId, labTestId);
        }
    }
}
