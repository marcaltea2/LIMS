using Applications.DTOs;

namespace LIMS.Models
{
    public class InventoryRequest
    {
        public InventoryItemDto Item { get; set; }
        public int Qty { get; set; }
    }
}
