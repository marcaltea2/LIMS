using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Common.Helpers.Models
{
    public class InventoryCategorySummary
    {
        public int CategoryId { get; set; }
        public string CategoryName { get; set; }
        public int TotalItems { get; set; }
        public int CriticalItems { get; set; }
    }
}
