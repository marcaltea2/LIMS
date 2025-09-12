namespace LIMS.ViewModels
{
    public class SampleListVM
    {
        public string ProductName { get; set; }
        public string SampleSource { get; set; }
        public DateTime SampledDate { get; set; }
        public int Quantity { get; set; }
        public string RequestedBy { get; set; }
        public string Status { get; set; }
    }
}
