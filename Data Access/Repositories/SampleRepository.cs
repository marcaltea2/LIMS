using Data_Access.DbContext;
using Domain.Entities;
using Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Runtime.InteropServices.Marshalling;
using System.Text;
using System.Threading.Tasks;

namespace Data_Access.Repositories
{
    public class SampleRepository : Repository<Sample>, ISampleRepository
    {
        private readonly ApplicationDbContext _db;
        public SampleRepository(ApplicationDbContext db) : base(db)
        {
            _db = db;
        }

        public async Task<Sample?> UpdateStatus(Guid sampleId, int statusId)
        {
            var existingSample = await _db.Samples
                    .FirstOrDefaultAsync(s => s.SampleId == sampleId);

            if (existingSample == null)
            {
                return null;
            }

            existingSample.StatusId = statusId;

            return existingSample;
        }

        public async Task<Sample?> UpdateStatus(Sample sample)
        {
            var existingSample = await BuildIncludes(false)
                    .FirstOrDefaultAsync(s => s.SampleId == sample.SampleId);

            if (existingSample == null)
            {
                return null;
            }

            existingSample.IsReceived = sample.IsReceived;
            existingSample.DateReceived = sample.DateReceived;
            existingSample.ReceivedById = sample.ReceivedById;
            existingSample.IsReturned = sample.IsReturned;
            existingSample.DateReturned = sample.DateReturned;
            existingSample.ReturnedById = sample.ReturnedById;
            existingSample.Remarks = sample.Remarks;

            return existingSample;
        }

        public async Task<Sample?> GetSample(Expression<Func<Sample, bool>> filter, bool isArchived = false)
        {
            return await BuildIncludes(isArchived)
               .FirstOrDefaultAsync(filter);
        }

        public async Task<IEnumerable<Sample>> GetSamples(Expression<Func<Sample, bool>>? filter = null, bool isArchived = false)
        {
            var query = BuildIncludes(isArchived);

            if (filter != null)
            {
                query = query.Where(filter);
            }

            return await query.OrderBy(s => s.SampledDate).ToListAsync();
        }

        public async Task<int> GetSamplesCount(Expression<Func<Sample, bool>>? filter = null, bool isArchived = false)
        {
            var query = BuildIncludes(isArchived);

            if (query == null)
            {
                return 0;
            }

            if (filter != null)
            {
                query = query.Where(filter);
            }

            return await query.CountAsync();
        }

        private IQueryable<Sample> BuildIncludes(bool isArchived)
        {
            return _db.Samples
                    .Include(s => s.ChainOfCustody)
                        .ThenInclude(c => c.CreatedByUser)
                    .Include(s => s.ChainOfCustody)
                        .ThenInclude(c => c.Client)
                    .Include(s => s.Product)
                    .Include(s => s.SampleStatus)
                    .Include(s => s.LaboratoryTest)
                        .ThenInclude(l => l.TestedBy)
                    .Where(s => s.LaboratoryTest == null || (s.LaboratoryTest.IsActive && s.LaboratoryTest.IsArchived==isArchived));
        }
    }
}
