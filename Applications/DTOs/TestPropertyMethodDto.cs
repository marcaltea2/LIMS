using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Applications.DTOs
{
    public class TestPropertyMethodDto
    {
        public int TestPropertyMethodId { get; set; }
        public string TestPropertyMethodName { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
