using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Interfaces
{
    public interface IActivityLoggerRepository
    {
        Task LogInfoAsync(string action, string message);
        Task LogErrorAsync(Guid logId, string action, Exception ex);
    }
}
