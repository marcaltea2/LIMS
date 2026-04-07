using Dapper;
using Data_Access.DbContext;
using Domain.Entities;
using Domain.Interfaces;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Data_Access.Repositories
{
    public class ChainOfCustodyRepository : Repository<ChainOfCustody>, IChainOfCustodyRepository
    {
        private readonly ApplicationDbContext _db;
        private readonly string _connectionString;

        public ChainOfCustodyRepository(ApplicationDbContext db, IConfiguration config) : base(db)
        {
            _db = db;
            _connectionString = config.GetConnectionString("ConnString")
                ?? throw new InvalidOperationException("Connection string 'Default Connection' not found.");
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
             
            return existingCOC;
        }

        public async Task<ChainOfCustody> GetChainOfCustody(int cocId)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                using (var multi = await connection.QueryMultipleAsync(
                    "sp_GetChainOfCustody",
                    new { COCId = cocId },
                    commandType: CommandType.StoredProcedure))
                {
                    var cocRow = (await multi.ReadAsync<dynamic>()).FirstOrDefault();
                    if (cocRow == null) return null;

                    var coc = new ChainOfCustody
                    {
                        COCId = cocRow.COCId,
                        COCNumber = cocRow.COCNumber,
                        ClientId = cocRow.ClientId,
                        IsRegularTAT = cocRow.IsRegularTAT,
                        ORNumber = cocRow.ORNumber,
                        Comments = cocRow.Comments,
                        IsActive = cocRow.IsActive,
                        CreatedBy = cocRow.CreatedBy,
                        CreatedDate = cocRow.CreatedDate,
                        ModifiedBy = cocRow.ModifiedBy,
                        ModifiedDate = cocRow.ModifiedDate,
                        Client = new Client { ClientId = cocRow.ClientId, ClientName = cocRow.ClientName, ContactPerson = cocRow.ContactPerson, ClientType = cocRow.ClientType, PhoneNo = cocRow.PhoneNo, FaxNo = cocRow.FaxNo, ClientAddress = cocRow.ClientAddress },
                        CreatedByUser = new User { Id = cocRow.CreatedUserId, UserName = cocRow.CreatedByUserName, FirstName = cocRow.CreatedByFirstName, MiddleInitial = cocRow.CreatedByMiddleInitial, LastName = cocRow.CreatedByLastName },
                        ModifiedByUser = cocRow.ModifiedUserId != null ? new User { Id = cocRow.ModifiedUserId, UserName = cocRow.ModifiedByUserName, FirstName = cocRow.ModifiedByFirstName, MiddleInitial = cocRow.ModifiedByMiddleInitial, LastName = cocRow.ModifiedByLastName } : null,
                        Samples = (await multi.ReadAsync<dynamic>()).Select(s => new Sample
                        {
                            SampleId = s.SampleId,
                            COCId = s.COCId,
                            ProductId = s.ProductId,
                            SampleSource = s.SampleSource,
                            SampledDate = s.SampledDate,
                            UomId = s.UomId,
                            Quantity = s.Quantity,
                            Remarks = s.Remarks,
                            Notes = s.Notes,
                            StatusId = s.StatusId,
                            DateReceived = s.DateReceived,
                            DateReturned = s.DateReturned,
                            IsReceived = s.IsReceived,
                            IsReturned = s.IsReturned,
                            ReceivedById = s.ReceivedById,
                            TestPropertyCategoryId = s.TestPropertyCategoryId,
                            ReturnedById = s.ReturnedById,
                            Product = new Product { ProductId = s.ProductId, ProductCode = s.ProductCode, ProductName = s.ProductName, ProductTypeId = s.ProductTypeId, ProductType = new ProductType { ProductTypeId = s.ProductTypeId, ProductTypeName = s.ProductTypeName } },
                            SampleStatus = new SampleStatus { StatusId = s.StatusId, StatusName = s.StatusName },
                            TestPropertyCategory = s.TestPropertyCategoryId != null ? new TestPropertyCategory { TestPropertyCategoryId = s.TestId, TestPropertyCategoryName = s.TestName } : null
                        }).ToList()
                    };

                    return coc;
                }
            }
        }

        public async Task<IEnumerable<ChainOfCustody>> GetChainOfCustodies(int clientId)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                var result = new List<ChainOfCustody>();

                using (var multi = await connection.QueryMultipleAsync(
                    "sp_GetChainOfCustodiesWithPendingLabTest",
                    new { ClientId = clientId },
                    commandType: CommandType.StoredProcedure))
                {
                    var rows = await multi.ReadAsync();

                    foreach (var row in rows)
                    {
                        var coc = new ChainOfCustody
                        {
                            COCId = row.COCId,
                            COCNumber = row.COCNumber,
                            ClientId = row.ClientId,
                            IsRegularTAT = row.IsRegularTAT,
                            ORNumber = row.ORNumber,
                            Comments = row.Comments,
                            IsActive = row.IsActive,
                            CreatedBy = row.CreatedBy,
                            CreatedDate = row.CreatedDate,
                            ModifiedBy = row.ModifiedBy,
                            ModifiedDate = row.ModifiedDate,

                            Client = new Client
                            {
                                ClientId = row.ClientId,
                                ClientName = row.ClientName,
                                ContactPerson = row.ContactPerson,
                                ClientType = row.ClientType,
                                PhoneNo = row.PhoneNo,
                                FaxNo = row.FaxNo
                            },

                            CreatedByUser = new User
                            {
                                Id = row.Id,
                                UserName = row.CreatedByUserName
                            },

                            ModifiedByUser = row.ModifiedUserId != null ? new User
                            {
                                Id = row.ModifiedUserId,
                                UserName = row.ModifyByUserName ?? string.Empty
                            } : null
                        };

                        result.Add(coc);
                    }
                }

                return result;
            }
        }

        public async Task<string> GenerateCOCNumber(string labLocationCode, string clientCode)
        {
            var year = DateTime.UtcNow.Year;

            // Get the latest record for the same location, product type, and year
            var lastCOC = await _db.ChainOfCustodies
                .Where(t => t.CreatedDate.Year == year)
                .OrderByDescending(t => t.COCId)
                .Select(t => t.COCNumber)
                .FirstOrDefaultAsync();

            int nextSeq = 1;

            if (!string.IsNullOrEmpty(lastCOC))
            {
                // Extract the last sequence part
                var parts = lastCOC.Split('-'); // e.g., ["LR", "2025", "L", "00001"]
                if (parts.Length == 4 && int.TryParse(parts[3], out int lastSeq))
                {
                    nextSeq = lastSeq + 1;
                }
            }

            // Format: {Location}-{Year}-{ProductType}-{Sequence:00001}
            var newCOC = $"{labLocationCode}-{year}-{clientCode}-{nextSeq:D5}";
            return newCOC;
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
                var sampleIdsToDelete = samplesToDelete.Select(s => s.SampleId).ToList();

                // Delete Related Sample Histories
                var historiesToDelete = _db.SampleHistories.Where(h => sampleIdsToDelete.Contains(h.SampleId));

                _db.SampleHistories.RemoveRange(historiesToDelete);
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
                existingSample.TestPropertyCategoryId = updatedSample.TestPropertyCategoryId;
                existingSample.Notes = updatedSample.Notes;
            }

            // ADD - Add new samples (those with empty GUID or not in existing list)
            var samplesToAdd = newSamples.Where(s => s.SampleId == Guid.Empty || !existingSampleIds.Contains(s.SampleId)).ToList();
            foreach (var newSample in samplesToAdd)
            {
                newSample.SampleId = Guid.NewGuid();
                newSample.COCId = existingCOC.COCId;
                await _db.Samples.AddAsync(newSample);
            }
        }


    }
}
