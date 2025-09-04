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
    public interface ISampleService
    {
        Task<SampleDto?> Get(Expression<Func<Sample, bool>> filter);
        Task<IEnumerable<SampleDto>?> GetAll(Expression<Func<Sample, bool>>? filter = null);
    }
}
