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
        public async Task<byte[]> GenerateReportAsync<T>(
                    string reportPath,
                    string dataSourceName,
                    IEnumerable<T> data,
                    string format = "PDF")
        {
            if (string.IsNullOrWhiteSpace(reportPath))
                throw new ArgumentException("Report path cannot be null or empty.", nameof(reportPath));

            if (!File.Exists(reportPath))
                throw new FileNotFoundException("RDLC file not found.", reportPath);

            using var localReport = new LocalReport();

            // Safely load report definition
            using (var stream = File.OpenRead(reportPath))
            {
                localReport.LoadReportDefinition(stream);
            }

            // Clear old datasources (safety if reused)
            localReport.DataSources.Clear();
            localReport.DataSources.Add(new ReportDataSource(dataSourceName, data));

            // Render report
            var result = localReport.Render(
                format,
                null,
                out string mimeType,
                out string encoding,
                out string fileNameExtension,
                out string[] streams,
                out Warning[] warnings
            );

            return await Task.FromResult(result);
        }

    }
}
