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
    public interface IUnitOfMeasureService
    {
        Task<IEnumerable<UnitOfMeasureDto>?> GetAll(Expression<Func<UnitOfMeasure, bool>>? filter = null, string? includeProperties = null);
        Task<UnitOfMeasureDto?> Get(Expression<Func<UnitOfMeasure, bool>> filter, string? includeProperties = null);
    }
}
