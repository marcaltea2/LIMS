using Applications.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Reporting.NETCore;

namespace Applications.Services
{
    public class ReportService : IReportService
    {
        public async Task<byte[]> GenerateReportAsync<T>(string reportPath, string dataSourceName, IEnumerable<T> data, string format = "PDF")
        {
            if (string.IsNullOrWhiteSpace(reportPath))
                throw new ArgumentException("Report path cannot be null.", nameof(reportPath));

            using var localReport = new LocalReport();
            localReport.LoadReportDefinition(File.OpenRead(reportPath));

            localReport.DataSources.Add(new ReportDataSource(dataSourceName, data));

            string mimeType, encoding, fileNameExtension;
            Warning[] warnings;
            string[] streams;

            // Render the report
            var result = localReport.Render(
                format, null,
                out mimeType, out encoding, out fileNameExtension,
                out streams, out warnings
            );

            return await Task.FromResult(result);
        }
    }
}
