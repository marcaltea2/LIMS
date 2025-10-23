using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tests.Data
{
    public static class ProductTypeTemplateData
    {
        public static List<ProductTypeTemplate> GetTemplates() => new()
    {
        new ProductTypeTemplate { ProductTypeTemplateId = 1, ProductTypeId = 1, TestPropertyId = 1, RowNumber = 1 },
        new ProductTypeTemplate { ProductTypeTemplateId = 2, ProductTypeId = 1, TestPropertyId = 2, RowNumber = 2 },
        new ProductTypeTemplate { ProductTypeTemplateId = 3, ProductTypeId = 2, TestPropertyId = 3, RowNumber = 1 }
    };
    }
}
