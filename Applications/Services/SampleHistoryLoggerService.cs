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

        public async Task LogSampleHistory(string action, string message, Guid sampleId, int? labTestId, int? testedById = null)
        {
            var context = _httpContextAccessor.HttpContext;
            var currentUserId = int.TryParse(context?.User.GetUserId(), out var id) ? id : 0;
            int userId = testedById ?? currentUserId;
            var roleId = _httpContextAccessor.HttpContext?.User.GetRoleId() ?? 0;

            await _unitOfWork.SampleHistory.LogSampleHistory(action, message, userId, roleId, sampleId, labTestId);
        }
    }
}
