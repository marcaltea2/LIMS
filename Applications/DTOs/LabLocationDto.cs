using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Applications.DTOs
{
    public class LabLocationDto
    {
        public int LabLocationId { get; set; }
        public string Name { get; set; }
        public string Code { get; set; }
        public string Site { get; set; }
        public string Address { get; set; }
    }
}
