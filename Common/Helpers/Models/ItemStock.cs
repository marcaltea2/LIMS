using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Common.Helpers.Models
{
    public class ItemStock
    {
        public int ItemId { get; set; }
        public string ItemName { get; set; } = string.Empty;
        public int AvailableStock { get; set; }
        public bool IsCritical { get; set; }
    }
}
