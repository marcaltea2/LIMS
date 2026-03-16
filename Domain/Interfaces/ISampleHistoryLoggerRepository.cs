using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Interfaces
{
    public interface ISampleHistoryLoggerRepository
    {
        Task LogSampleHistory(string action, string message, int userId, int roleId, Guid sampleId, int? labTestId);
    }
}
