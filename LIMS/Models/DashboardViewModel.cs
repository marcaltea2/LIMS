using Common.Helpers.Models;

namespace LIMS.Models
{
    public class DashboardViewModel
    {
        public int SamplesForTesting { get; set; }
        public int ReportsForCertification { get; set; }
        public int ReportsForApproval { get; set; }
        public int InventoryItems { get; set; }
        public int CriticalItems { get; set; }
        public int Equipments { get; set; }
        public int ArchivedReports { get; set; }
        public int ApprovedReports { get; set; }
        public int CertifiedReports { get; set; }
        public int TestedSamples { get; set; }
        public List<SampleListVM> SampleList { get; set; }
        public List<InventoryCategorySummary> InventoryCategorySummaries { get; set; }
    }
}
