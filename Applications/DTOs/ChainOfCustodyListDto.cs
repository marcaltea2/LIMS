using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Applications.DTOs
{
    public class ChainOfCustodyListDto
    {
        public int COCId { get; set; }
        public DateTime CreatedDate { get; set; }
        public string ClientName { get; set; }
        public string CreatedByName { get; set; }
    }
}
