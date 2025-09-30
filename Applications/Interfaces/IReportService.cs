using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Applications.Interfaces
{
    public interface IReportService
    {
        Task<byte[]> GenerateReportAsync(
            string reportPath,
            DataSet dataSet,
            string format = "PDF");
    }
}
