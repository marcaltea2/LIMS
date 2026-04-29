using Common.Helpers.Models;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Interfaces
{
    public interface IProductTypeTemplateRepository : IRepository<ProductTypeTemplate>
    {
        Task DeleteTemplate(int productTypeId);
        Task SaveTemplates(int productTypeId, int testPropertyCategoryId, IEnumerable<TemplateRow> templates);
    }
}
