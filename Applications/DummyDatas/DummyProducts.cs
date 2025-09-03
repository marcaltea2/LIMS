using Applications.DTOs;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Applications.DummyDatas
{
    public static class DummyProducts
    {
        public static List<ProductDto> Products = new List<ProductDto>
        {
            new ProductDto
            {
                ProductId = 1,
                ProductCode = "PETRON-DIESELMAX",
                ProductName = "Petron DieselMax Euro 5",
                ProductTypeId = 1,
                IsActive = true,
                ProductType = DummyProductTypes.Types.First(t => t.ProductTypeId == 1)
            },
            new ProductDto
            {
                ProductId = 2,
                ProductCode = "PETRON-XCS",
                ProductName = "Petron XCS Premium Gasoline",
                ProductTypeId = 2,
                IsActive = true,
                ProductType = DummyProductTypes.Types.First(t => t.ProductTypeId == 2)
            },
            new ProductDto
            {
                ProductId = 3,
                ProductCode = "PETRON-TURBO-DIESEL",
                ProductName = "Petron Turbo Diesel",
                ProductTypeId = 1,
                IsActive = true,
                ProductType = DummyProductTypes.Types.First(t => t.ProductTypeId == 1)
            },
            new ProductDto
            {
                ProductId = 4,
                ProductCode = "PETRON-SUPER-HP",
                ProductName = "Petron Super HP Lubricating Oil",
                ProductTypeId = 3,
                IsActive = true,
                ProductType = DummyProductTypes.Types.First(t => t.ProductTypeId == 3)
            },
            new ProductDto
            {
                ProductId = 5,
                ProductCode = "PETRON-ASPHALT-INDUSTRIAL",
                ProductName = "Petron Industrial Grade Asphalt",
                ProductTypeId = 4,
                IsActive = true,
                ProductType = DummyProductTypes.Types.First(t => t.ProductTypeId == 4)
            },
            new ProductDto
            {
                ProductId = 6,
                ProductCode = "PETRON-LPG-ELITE",
                ProductName = "Petron Gasul Elite 11kg LPG",
                ProductTypeId = 2,
                IsActive = true,
                ProductType = DummyProductTypes.Types.First(t => t.ProductTypeId == 2)
            }
        };
    }
}
