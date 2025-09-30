using Applications.Interfaces;
using Microsoft.Reporting.NETCore;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Applications.Services
{
    public class ReportService : IReportService
    {
        public async Task<byte[]> GenerateReportAsync(
            string reportPath,
            DataSet dataSet,
            string format = "PDF")
        {
            if (string.IsNullOrWhiteSpace(reportPath))
                throw new ArgumentException("Report path cannot be null or empty.", nameof(reportPath));

            if (!File.Exists(reportPath))
                throw new FileNotFoundException("RDLC file not found.", reportPath);

            using var localReport = new LocalReport();

            using (var stream = File.OpenRead(reportPath))
            {
                localReport.LoadReportDefinition(stream);
            }

            localReport.DataSources.Clear();

            // Add each DataTable in the DataSet as a separate data source
            foreach (DataTable table in dataSet.Tables)
            {
                localReport.DataSources.Add(new ReportDataSource(table.TableName, table));
            }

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
