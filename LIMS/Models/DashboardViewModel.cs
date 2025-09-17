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
        public List<SampleListVM> SampleList { get; set; }
    }
}
