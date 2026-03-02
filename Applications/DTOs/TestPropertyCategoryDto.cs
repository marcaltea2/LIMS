using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Applications.DTOs
{
    public class TestPropertyCategoryDto
    {
        public int TestPropertyCategoryId { get; set; }
        public string TestPropertyCategoryName { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
