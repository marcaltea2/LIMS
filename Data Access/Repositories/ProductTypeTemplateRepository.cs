using Common.Helpers.Models;
using Data_Access.DbContext;
using Domain.Entities;
using Domain.Interfaces;
using Microsoft.Identity.Web.TokenCacheProviders.InMemory;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data_Access.Repositories
{
    public class ProductTypeTemplateRepository : Repository<ProductTypeTemplate>, IProductTypeTemplateRepository
    {
        private readonly ApplicationDbContext _db;

        public ProductTypeTemplateRepository(ApplicationDbContext db) : base(db)
        {
            _db = db;
        }

        public async Task DeleteTemplate (int productTypeId)
        {
            var existing = _db.ProductTypeTemplates.Where(t => t.ProductTypeId == productTypeId);
            _db.ProductTypeTemplates.RemoveRange(existing);
        }

        public async Task SaveTemplates(int productTypeId, int testPropertyCategoryId, IEnumerable<TemplateRow> templates)
        {
            // Step 1: Remove all existing templates for this product type
            var existing = _db.ProductTypeTemplates
                .Where(t => t.ProductTypeId == productTypeId);

            _db.ProductTypeTemplates.RemoveRange(existing);

            // Step 2: Create new templates based on UI order
            var newTemplates = templates.Select(t => new ProductTypeTemplate
            {
                ProductTypeId = productTypeId,
                TestPropertyCategoryId = testPropertyCategoryId,
                TestPropertyId = t.TestPropertyId,
                RowNumber = t.RowNumber
            }).ToList();

            if (newTemplates.Any())
            {
                await _db.ProductTypeTemplates.AddRangeAsync(newTemplates);
            }

            // Step 3: Save in a single transaction
            await _db.SaveChangesAsync();
        }
    }
}
