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
    public interface ILabLocationService
    {
        Task<LabLocationDto> Save(LabLocationDto dto);
        Task<LabLocationDto> Update(LabLocationDto dto);
        Task<bool> Delete(int id);
        Task<IEnumerable<LabLocationDto>?> GetAll(Expression<Func<LabLocation, bool>>? filter = null, string? includeProperties = null);
        Task<LabLocationDto?> Get(Expression<Func<LabLocation, bool>> filter, string? includeProperties = null);
    }
}
