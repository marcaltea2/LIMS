using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class TestProperty
    {
        [Key]
        public int TestPropertyId { get; set; }
        public string PropertyName { get; set; }
        public string TestMethod { get; set; }
    }
}
