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
        public int TestPropertyCategoryId { get; set; }
        public int TestPropertyMethodId { get; set; }
        public bool IsActive { get; set; } = true;

        public TestPropertyCategory TestPropertytCategory { get; set; }
        public TestPropertyMethod TestPropertyMethod { get; set; }
    }
}
