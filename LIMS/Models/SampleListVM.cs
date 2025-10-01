namespace LIMS.Models
{
    public class SampleListVM
    {
        public Guid SampleId { get; set; }
        public int LabTestId { get; set; }
        public int COCId { get; set; }
        public string ClientName { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public string SampleSource { get; set; } = string.Empty;
        public DateTime SampledDate { get; set; }
        public int Quantity { get; set; }
        public string RequestedBy { get; set; } = string.Empty;
        public string TestedBy { get; set; } = string.Empty;
        public int StatusId { get; set; }
        public string Status { get; set; } = string.Empty;
        public string LabTestNumber { get; set; } = string.Empty;
        public string RequestStatus { get; set; }
        public string Remarks { get; set; }
    }
}
