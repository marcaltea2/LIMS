using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Applications.DTOs
{
    public class ProductTypeDto
    {
        public int ProductTypeId { get; set; }
        public string ProductTypeName { get; set; }

        public ICollection<ProductTypeTemplateDto> ProductTypeTemplates { get; set; }
    }
}
