using Common.Constants;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class InventoryTransaction
    {
        [Key]
        public int TransactionId { get; set; }
        public int ItemId { get; set; }
        public TransactionType TransactionType { get; set; }
        public int Quantity { get; set; }
        public DateTime TransactionDate { get; set; }
        public int LabLocationId { get; set; }
        public int CreatedById { get; set; }
        public DateTime CreatedDate { get; set; }
        public int? ModifiedById { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public bool IsActive { get; set; }

        public virtual InventoryItem InventoryItem { get; set; }
        public virtual LabLocation LabLocation { get; set; }
        public virtual User CreatedBy { get; set; }
        public virtual User? ModifiedBy { get; set; }
    }
}
