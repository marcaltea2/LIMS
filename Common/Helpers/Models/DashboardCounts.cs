namespace Common.Helpers.Models
{
    public class DashboardCounts
    {
        public int RequestForTesting { get; set; } = 0;
        public int SamplesForTesting { get; set; } = 0;
        public int TestedSamples { get; set; } = 0;
        public int ReportsForCertification { get; set; } = 0;
        public int CertifiedReports { get; set; } = 0;
        public int ReportsForApproval { get; set; } = 0;
        public int ApprovedReports { get; set; } = 0;
        public int ArchivedReports { get; set; } = 0;

        public int NoOfStocks { get; set; } = 0;
        public int NoOfCriticalStocks { get; set; } = 0;
        public int NoOfEquipments { get; set; } = 0;
    }
}
