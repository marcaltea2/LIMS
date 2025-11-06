using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tests.Data
{
    public static class ProductData
    {
        public static List<Product> GetProducts() => new()
    {
        new Product { ProductId = 1, ProductName = "Diesel", ProductTypeId = 1, IsActive = true },
        new Product { ProductId = 2, ProductName = "Lubricant", ProductTypeId = 2, IsActive = true },
        new Product { ProductId = 3, ProductName = "LPG", ProductTypeId = 3, IsActive = false }
    };
    }
}
