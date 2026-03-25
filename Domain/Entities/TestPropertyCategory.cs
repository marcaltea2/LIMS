using Org.BouncyCastle.Asn1;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class TestPropertyCategory : BaseEntity
    {
        [Key]
        public int TestPropertyCategoryId { get; set; }
        public string TestPropertyCategoryName { get; set; }
        public int ProductTypeId { get; set; }
        public bool IsActive { get; set; } = true;

        public ProductType ProductType { get; set; }
    }
}
