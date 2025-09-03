using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class RoleModuleAccess
    {
        public int RoleId { get; set; }
        public int ModuleId { get; set; }
        public bool CanRead { get; set; }
        public bool CanWrite { get; set; }
        public bool CanDelete { get; set; }

        public Role Role { get; set; }
        public Module Module { get; set; }
    }
}
