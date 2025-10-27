namespace LIMS.Models
{
    public class ChainOfCustodyListVM
    {
        public int COCId { get; set; }
        public string COCNumber { get; set; }
        public DateTime CreatedDate { get; set; }
        public string ClientName { get; set; }
        public string CreatedByName { get; set; }
        public DateTime? ModifiedDate { get; set; }
    }
}
