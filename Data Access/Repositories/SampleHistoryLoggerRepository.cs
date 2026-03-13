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
    public class SampleHistoryLoggerRepository : ISampleHistoryLoggerRepository
    {
        private readonly ApplicationDbContext _db;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public SampleHistoryLoggerRepository(ApplicationDbContext db, IHttpContextAccessor httpContextAccessor)
        {
            _db = db;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task LogSampleHistory(string action, string message, int userId, int roleId, Guid SampleId)
        {
            var sampleHistory = new SampleHistory
            {
                SampleHistoryId = Guid.NewGuid(),
                SampleId = SampleId,
                Action = action,
                UserId = userId,
                RoleId = roleId,
                TimeStamp = DateTime.UtcNow,
                Remarks = message
            };

            _db.SampleHistories.Add(sampleHistory);
            await _db.SaveChangesAsync();
        }
    }
}
