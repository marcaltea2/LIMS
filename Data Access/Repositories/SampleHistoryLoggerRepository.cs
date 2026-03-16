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

        public async Task LogSampleHistory(string action, string? remarks, int userId, int roleId, Guid sampleId, int? labTestId)
        {
            var sampleHistory = new SampleHistory
            {
                SampleHistoryId = Guid.NewGuid(),
                SampleId = sampleId,
                LabTestId = labTestId,
                Action = action,
                UserId = userId,
                RoleId = roleId,
                TimeStamp = DateTime.UtcNow,
                Remarks = remarks
            };

            _db.SampleHistories.Add(sampleHistory);
            await _db.SaveChangesAsync();
        }
    }
}
