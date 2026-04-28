using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class ProductTypeTemplate : BaseEntity
    {
        [Key]
        public int ProductTypeTemplateId { get; set; }
        public int ProductTypeId { get; set; }
        public int TestPropertyCategoryId { get; set; }
        public int TestPropertyId { get; set; }
        public int RowNumber { get; set; }

        public ProductType ProductType { get; set; }
        public TestProperty TestProperty { get; set; }
        public TestPropertyCategory TestPropertyCategory{ get; set;}
    }
}
