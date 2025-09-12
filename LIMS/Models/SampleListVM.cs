namespace LIMS.Models
{
    public class SampleListVM
    {
        public Guid SampleId { get; set; }
        public int LabTestId { get; set; }
        public string ClientName { get; set; }
        public string ProductName { get; set; }
        public string SampleSource { get; set; }
        public DateTime SampledDate { get; set; }
        public int Quantity { get; set; }
        public string RequestedBy { get; set; }
        public int StatusId { get; set; }
        public string Status { get; set; }
        public string LabTestNumber { get; set; }
    }
}
