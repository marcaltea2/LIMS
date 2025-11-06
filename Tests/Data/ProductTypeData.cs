using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tests.Data
{
    public class ProductTypeData
    {
        public static List<ProductType> GetProductTypes() => new()
    {
        new ProductType { ProductTypeId = 1, ProductTypeName = "Fuel" },
        new ProductType { ProductTypeId = 2, ProductTypeName = "Oil" },
        new ProductType { ProductTypeId = 3, ProductTypeName = "Gas" }
    };
    }
}
