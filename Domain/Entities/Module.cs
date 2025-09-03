using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class Module
    {
        public int ModuleId { get; set; }
        public string ModuleName { get; set; }
        public string TableName { get; set; }

        public ICollection<RoleModuleAccess> RoleModulesAccess { get; set; }
    }
}
