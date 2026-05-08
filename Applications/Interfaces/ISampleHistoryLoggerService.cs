using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Applications.Interfaces
{
    public interface ISampleHistoryLoggerService
    {
        Task LogSampleHistory(string action, string message, Guid sampleId, int? labTestId, int? testedById = null);
    }
}
