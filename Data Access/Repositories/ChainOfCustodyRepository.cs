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
            existingCOC.IsRegularTAT = entity.IsRegularTAT;
            existingCOC.ORNumber = entity.ORNumber;
            existingCOC.Comments = entity.Comments;
            existingCOC.ModifiedBy = entity.ModifiedBy;
            existingCOC.ModifiedDate = entity.ModifiedDate;

            await UpdateSamplesAsync(existingCOC, entity.Samples?.ToList() ?? new List<Sample>());
             
            //var samplesToRemove = existingCOC.Samples
            //    .Where(s => !entity.Samples.Any(es => es.SampleId == s.SampleId))
            //    .ToList();

            //foreach (var sample in samplesToRemove) 
            //{ 
            //    existingCOC.Samples.Remove(sample);
            //    _db.Samples.Remove(sample); // Mark the sample for deletion
            //}

            //// Add or update samples
            //foreach (var sample in entity.Samples)
            //{
            //    var existingSample = existingCOC.Samples
            //        .FirstOrDefault(s => s.SampleId == sample.SampleId);

            //    if (existingSample != null)
            //    {
            //        // Update existing sample properties
            //        existingSample.ProductId = sample.ProductId;
            //        existingSample.SampleSource = sample.SampleSource;
            //        existingSample.SampledDate = sample.SampledDate;
            //        existingSample.Quantity = sample.Quantity;
            //        existingSample.TestRequired = sample.TestRequired;
            //        existingSample.Notes = sample.Notes;
            //        existingSample.StatusId = 1;
            //        existingSample.LaboratoryTest = null;
            //    }
            //    else
            //    {
            //        // Add new sample
            //        sample.COCId = existingCOC.COCId;
            //        sample.StatusId = 1;
            //        existingCOC.Samples.Add(sample);
            //        //await _db.SaveChangesAsync();
            //    }

            //}

            //_db.Entry(existingCOC).State = EntityState.Modified;
            //await _db.SaveChangesAsync();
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

        private async Task UpdateSamplesAsync(ChainOfCustody existingCOC, List<Sample> newSamples)
        {
            var existingSamples = existingCOC.Samples.ToList();
            var newSampleIds = newSamples.Where(s => s.SampleId != Guid.Empty).Select(s => s.SampleId).ToList();
            var existingSampleIds = existingSamples.Select(s => s.SampleId).ToList();

            // DELETE - Remove samples that are not in the new list
            var samplesToDelete = existingSamples.Where(s => !newSampleIds.Contains(s.SampleId)).ToList();
            if (samplesToDelete.Any())
            {
                _db.Samples.RemoveRange(samplesToDelete);
            }

            // UPDATE - Update existing samples
            var samplesToUpdate = newSamples.Where(s => s.SampleId != Guid.Empty && existingSampleIds.Contains(s.SampleId)).ToList();
            foreach (var updatedSample in samplesToUpdate)
            {
                var existingSample = existingSamples.First(s => s.SampleId == updatedSample.SampleId);

                // Update properties
                existingSample.ProductId = updatedSample.ProductId;
                existingSample.SampleSource = updatedSample.SampleSource;
                existingSample.SampledDate = updatedSample.SampledDate;
                existingSample.Quantity = updatedSample.Quantity;
                existingSample.TestRequired = updatedSample.TestRequired;
                existingSample.Notes = updatedSample.Notes;
            }

            // ADD - Add new samples (those with empty GUID or not in existing list)
            var samplesToAdd = newSamples.Where(s => s.SampleId == Guid.Empty || !existingSampleIds.Contains(s.SampleId)).ToList();
            foreach (var newSample in samplesToAdd)
            {
                newSample.SampleId = Guid.NewGuid();
                newSample.COCId = existingCOC.COCId;
                _db.Samples.Add(newSample);
            }
        }
    }
}
