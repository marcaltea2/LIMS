using Common.Helpers;
using Data_Access.DbContext;
using Domain.Entities;
using Domain.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data_Access.Repositories
{
    public class ActivityLoggerRepository : IActivityLoggerRepository
    {
        private readonly ApplicationDbContext _db;
        private readonly ILogger<SampleHistoryLoggerRepository> _logger;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public ActivityLoggerRepository(ApplicationDbContext db, ILogger<SampleHistoryLoggerRepository> logger, IHttpContextAccessor httpContextAccessor)
        {
            _db = db;
            _logger = logger;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task LogInfoAsync(string action, string message, int? userId, string ipAddress)
        {
            _logger.LogInformation("{Action} - {Message}", action, message);

            var log = new Log
            {
                LogId = Guid.NewGuid(),
                UserId = userId,
                Action = action,
                TimeStamp = DateTime.UtcNow,
                IPAddress = ipAddress,
                IsError = false,
                ErrorMessage = null,
                StackTrace = null,
                Remarks = message
            };

            _db.Logs.Add(log);
            await _db.SaveChangesAsync();
        }

        public async Task LogErrorAsync(Guid logId, string action, Exception ex, int? userId, string ipAddress)
        {
            _logger.LogError(ex, "{Action} failed", action);

            var log = new Log
            {
                LogId = logId,
                UserId = userId,
                Action = action,
                TimeStamp = DateTime.UtcNow,
                IPAddress = ipAddress,
                IsError = true,
                ErrorMessage = ex.Message,
                StackTrace = ex.StackTrace,
                Remarks = ex.InnerException?.Message
            };

            _db.Logs.Add(log);
            await _db.SaveChangesAsync();
        }
    }
}
