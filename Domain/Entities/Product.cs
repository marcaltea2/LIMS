using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class Product : BaseEntity
    {
        [Key]
        public int ProductId { get; set; }
        public string? ProductCode { get; set; }
        public string ProductName { get; set; }
        public int ProductTypeId { get; set; }
        public bool IsActive { get; set; }

        public virtual ProductType ProductType { get; set; }
    }
}
