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
            var existing = _db.ProductTypeTemplates
                .Where(t => t.ProductTypeId == productTypeId)
                .ToList(); // materialize before removal

            bool isNew = !existing.Any();
            DateTime createdDate = isNew
                ? DateTime.UtcNow
                : existing.Min(t => t.CreatedDate);

            int createdBy = isNew
                ? 0 // will be set by DbContext SaveAsync
                : existing.First().CreatedBy;

            _db.ProductTypeTemplates.RemoveRange(existing);

            var newTemplates = templates.Select(t => new ProductTypeTemplate
            {
                ProductTypeId = productTypeId,
                TestPropertyCategoryId = testPropertyCategoryId,
                TestPropertyId = t.TestPropertyId,
                RowNumber = t.RowNumber,
                CreatedDate = createdDate,  // preserve original
                CreatedBy = createdBy,      // preserve original
            }).ToList();

            if (newTemplates.Any())
                await _db.ProductTypeTemplates.AddRangeAsync(newTemplates);

            await _db.SaveChangesAsync();
        }
    }
}
