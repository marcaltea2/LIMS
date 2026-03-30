using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class TestProperty : BaseEntity
    {
        [Key]
        public int TestPropertyId { get; set; }
        public string TestPropertyName { get; set; }
        public int TestPropertyCategoryId { get; set; }
        public int TestPropertyMethodId { get; set; }
        public bool IsActive { get; set; } = true;

        public TestPropertyCategory? TestPropertyCategory { get; set; }
        public TestPropertyMethod? TestPropertyMethod { get; set; }
    }
}
