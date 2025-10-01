using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Interfaces
{
    public interface ISampleRepository : IRepository<Sample>
    {
        Task<Sample?> UpdateStatus(Guid sampleId, int statusId);
        Task<Sample?> UpdateStatus(Sample sample);
        Task<Sample?> GetSample(Expression<Func<Sample, bool>> filter, bool isArchived = false);
        Task<IEnumerable<Sample>> GetSamples(Expression<Func<Sample, bool>>? filter = null, bool isArchived = false);
        Task<int> GetSamplesCount(Expression<Func<Sample, bool>>? filter = null, bool isArchived = false);
    }
}
