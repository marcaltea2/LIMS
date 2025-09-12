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
        Task<Sample?> GetSample(Expression<Func<Sample, bool>> filter);
        Task<IEnumerable<Sample>> GetSamples(Expression<Func<Sample, bool>>? filter = null);
    }
}
