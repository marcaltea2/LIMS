using Applications.DTOs;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Applications.Interfaces
{
    public interface IRoleService
    {
        Task<IEnumerable<RoleDto>?> GetAll(Expression<Func<Role, bool>>? filter = null, string? includeProperties = null);
    }
}
