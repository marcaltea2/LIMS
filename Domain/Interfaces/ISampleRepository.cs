using Common.Helpers.Models;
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
        Task<IEnumerable<SamplesList>> GetSamples(string category, string role, int? clientId, int userId);
        Task<Sample?> GetSample(Guid sampleId);
        Task<bool> ResubmitSample(Sample sample);
    }
}
