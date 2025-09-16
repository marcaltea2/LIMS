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
    public interface IEquipmentService
    {
        Task<EquipmentDto> Save(EquipmentDto dto);

        Task<EquipmentDto> Update(EquipmentDto dto);

        Task<bool> Delete(int id);

        Task<EquipmentDto?> Get(Expression<Func<Equipment, bool>> filter, string? includeProperties = null);

        Task<IEnumerable<EquipmentDto>?> GetAll(Expression<Func<Equipment, bool>>? filter = null, string? includeProperties = null);
    }
}
