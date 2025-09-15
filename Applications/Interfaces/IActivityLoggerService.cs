using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Applications.Interfaces
{
    public interface IActivityLoggerService
    {
        Task LogInfoAsync(string action, string message);
        Task LogErrorAsync(Guid logId, string action, Exception ex);
    }
}
