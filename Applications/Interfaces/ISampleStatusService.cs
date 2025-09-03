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
    public interface ISampleStatusService
    {
        Task<IEnumerable<SampleStatusDto>?> GetAll(Expression<Func<SampleStatus, bool>>? filter = null, string? includeProperties = null);
    }
}
