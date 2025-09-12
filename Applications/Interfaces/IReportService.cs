using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Applications.Interfaces
{
    public interface IReportService
    {
        Task<byte[]> GenerateReportAsync<T>(
            string reportPath,
            string dataSourceName,
            IEnumerable<T> data,
            string format = "PDF");
    }
}
