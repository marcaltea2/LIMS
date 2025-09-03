using Data_Access.DbContext;
using Domain.Entities;
using Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Data_Access.Repositories
{
    public class ChainOfCustodyRepository : Repository<ChainOfCustody>, IChainOfCustodyRepository
    {
        private readonly ApplicationDbContext _db;

        public ChainOfCustodyRepository(ApplicationDbContext db) : base(db)
        {
            _db = db;
        }

        public void SoftRemove(ChainOfCustody entity)
        {
            entity.IsActive = false;
            _db.ChainOfCustodies.Update(entity);
        }

        public async Task<ChainOfCustody?> UpdateCOC(ChainOfCustody entity)
        {
            var existingCOC = await _db.ChainOfCustodies
                    .Include(c => c.Samples)
                    .FirstOrDefaultAsync(c => c.COCId == entity.COCId);

            if (existingCOC == null)
            {
                return null;
            }
            // Update scalar properties of ChainOfCustody
            _db.Entry(existingCOC).CurrentValues.SetValues(entity);
            // Handle Samples
            // Remove samples that are no longer present
            foreach (var existingSample in existingCOC.Samples.ToList())
            {
                if (!entity.Samples.Any(s => s.SampleId == existingSample.SampleId))
                {
                    _db.Samples.Remove(existingSample);
                }
            }

            // Add or update samples
            foreach (var sample in entity.Samples)
            {
                var existingSample = existingCOC.Samples
                    .FirstOrDefault(s => s.SampleId == sample.SampleId);

                if (existingSample != null)
                {
                    // Update existing sample
                    _db.Entry(existingSample).CurrentValues.SetValues(sample);
                }
                else
                {
                    // Add new sample
                    existingCOC.Samples.Add(sample);
                }
            }

            await _db.SaveChangesAsync();
            return existingCOC;
        }

        public async Task<ChainOfCustody?> GetChainOfCustody(Expression<Func<ChainOfCustody, bool>> filter)
        {
            return await BuildIncludes()
                .FirstOrDefaultAsync(filter);
        }

        public async Task<IEnumerable<ChainOfCustody>> GetChainOfCustodies(Expression<Func<ChainOfCustody, bool>>? filter = null)
        {
            var query = BuildIncludes();

            if (filter != null)
            {
                query = query.Where(filter);
            }

            return await query.ToListAsync();
        }

        private IQueryable<ChainOfCustody> BuildIncludes()
        {
            return _db.ChainOfCustodies
                .Include(c => c.Client)
                .Include(c => c.Samples)
                    .ThenInclude(s => s.Product)
                .Include(c => c.Samples)
                    .ThenInclude(s => s.SampleStatus)
                .Include(c => c.Samples)
                    .ThenInclude(s => s.LaboratoryTest)
                .Include(c => c.CreatedByUser)
                .Include(c => c.ModifiedByUser);
        }
    }
}
