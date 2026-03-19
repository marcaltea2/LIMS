using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Common.Helpers.Models
{
    public class SaveTemplatesRequest
    {
        public int ProductTypeId { get; set; }
        public int TestPropertyCategoryId { get; set; }
        public List<TemplateRow> Templates { get; set; } = new();
    }
}
