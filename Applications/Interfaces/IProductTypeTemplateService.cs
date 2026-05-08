using Applications.DTOs;
using Common.Helpers.Models;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Applications.Interfaces
{
    public interface IProductTypeTemplateService
    {
        Task<IEnumerable<ProductTypeTemplateDto>?> GetAll(Expression<Func<ProductTypeTemplate, bool>>? filter = null, string? includeProperties = null);
        Task<bool> DeleteTemplate(int productTypeId);
        Task SaveTemplates(int productTypeId, int testPropertyCategoryId, IEnumerable<TemplateRow> templates);
    }
}
