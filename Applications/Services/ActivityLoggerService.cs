using Applications.Interfaces;
using Domain.Interfaces;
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

        public ActivityLoggerService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task LogInfoAsync(string action, string message) => await _unitOfWork.ActivityLogger.LogInfoAsync(action, message);

        public async Task LogErrorAsync(Guid logId, string action, Exception ex) => await _unitOfWork.ActivityLogger.LogErrorAsync(logId, action, ex);
    }
}
