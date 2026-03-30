using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class InventoryItem : BaseEntity
    {
        [Key]
        public int ItemId { get; set; }
        public string Name { get; set; }
        public int CategoryId { get; set; }
        public int CriticalLevel { get; set; }
        public bool IsActive { get; set; }

        public virtual InventoryItemCategory InventoryItemCategory { get; set; }

        public virtual ICollection<InventoryTransaction> InventoryTransactions { get; set; }
        = new List<InventoryTransaction>();
    }
}
