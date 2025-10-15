using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Applications.Interfaces
{
    public interface IAzureADService
    {
        Task<string?> GetAzureAdToken();
        Task<bool> IsAzureAdUser();
        Task<string?> GetAzureAdExternalToken();
    }
}
