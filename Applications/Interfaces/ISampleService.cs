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
        Task<Sample?> UpdateStatus(SampleDto sampleDto);
        Task<SampleDto?> Get(Expression<Func<Sample, bool>> filter, bool isArchived = false);
        Task<IEnumerable<SampleDto>?> GetAll(Expression<Func<Sample, bool>>? filter = null, bool isArchived = false);
        Task<int> GetSamplesCount(Expression<Func<Sample, bool>>? filter = null, bool isArchived = false);
    }
}
