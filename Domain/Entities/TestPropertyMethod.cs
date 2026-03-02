using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class TestPropertyMethod
    {
        [Key]
        public int TestPropertyMethodId { get; set; }
        public string TestPropertyMethodName { get; set; }
        public bool IsActive { get; set; } = true;

        public ICollection<TestProperty> TestProperties { get; set; }
    }
}
