namespace LIMS.Models
{
    public class DashboardCounts
    {
        public int SamplesForTesting { get; set; } = 0;
        public int ReportsForCertification { get; set; } = 0;
        public int ReportsForApproval { get; set; } = 0;
        public int NoOfStocks { get; set; } = 0;
        public int NoOfCriticalStocks { get; set; } = 0;
        public int NoOfEquipments { get; set; } = 0;
    }
}
