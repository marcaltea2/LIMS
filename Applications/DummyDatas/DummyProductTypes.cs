using Applications.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Applications.DummyDatas
{
    public static class DummyProductTypes
    {
        public static List<ProductTypeDto> Types = new List<ProductTypeDto>
        {
            new ProductTypeDto { ProductTypeId = 1, ProductTypeName = "Oil" },
            new ProductTypeDto { ProductTypeId = 2, ProductTypeName = "Gas" },
            new ProductTypeDto { ProductTypeId = 3, ProductTypeName = "Lubricants" },
            new ProductTypeDto { ProductTypeId = 4, ProductTypeName = "Asphalt" },
            new ProductTypeDto { ProductTypeId = 5, ProductTypeName = "Specialty Products" }
        };
    }
}
