using Common.Helpers.Models;
using Dapper;
using Data_Access.DbContext;
using Domain.Entities;
using Domain.Interfaces;
using iText.Commons.Actions.Contexts;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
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
        private readonly string _connectionString;

        public SampleRepository(ApplicationDbContext db, IConfiguration config) : base(db)
        {
            _db = db;
            _connectionString = config.GetConnectionString("ConnString")
                ?? throw new InvalidOperationException("Connection string 'Default Connection' not found.");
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
            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();

                var updateParams = new DynamicParameters();
                updateParams.Add("@SampleId", sample.SampleId, DbType.Guid);
                updateParams.Add("@IsReceived", sample.IsReceived);
                updateParams.Add("@DateReceived", sample.DateReceived);
                updateParams.Add("@ReceivedById", sample.ReceivedById);
                updateParams.Add("@IsReturned", sample.IsReturned);
                updateParams.Add("@DateReturned", sample.DateReturned);
                updateParams.Add("@ReturnedById", sample.ReturnedById);
                updateParams.Add("@Remarks", sample.Remarks);
                updateParams.Add("@StatusId", sample.StatusId);

                await connection.ExecuteAsync(
                    "sp_UpdateSampleStatus",
                    updateParams,
                    commandType: CommandType.StoredProcedure
                );
            }

            var result = await GetSample(sample.SampleId);

            return result;
        }

        public async Task<IEnumerable<SamplesList>> GetSamples(string category, string role, int? clientId, int userId)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                var parameters = new DynamicParameters();
                parameters.Add("@Category", category);
                parameters.Add("@Role", role);
                parameters.Add("@ClientId", clientId);
                parameters.Add("@UserId", userId);

                var samples = await connection.QueryAsync<SamplesList>(
                    "sp_GetSamples",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );

                return samples;
            }
        }

        public async Task<Sample?> GetSample(Guid sampleId)
        {
            using var connection = new SqlConnection(_connectionString);
            var parameters = new DynamicParameters();
            parameters.Add("@SampleId", sampleId, DbType.Guid);

            using var multi = await connection.QueryMultipleAsync("sp_GetSampleFull", parameters, commandType: CommandType.StoredProcedure);

            var sample = await multi.ReadFirstOrDefaultAsync<Sample>();
            if (sample == null) return null;

            sample.Product = await multi.ReadFirstOrDefaultAsync<Product>();
            sample.Product.ProductType = await multi.ReadFirstOrDefaultAsync<ProductType>();
            sample.SampleStatus = await multi.ReadFirstOrDefaultAsync<SampleStatus>();
            sample.ChainOfCustody = await multi.ReadFirstOrDefaultAsync<ChainOfCustody>();
            sample.UOM = await multi.ReadFirstOrDefaultAsync<UnitOfMeasure>();

            if (sample.ChainOfCustody != null)
            {
                sample.ChainOfCustody.Client = await multi.ReadFirstOrDefaultAsync<Client>();
                sample.ChainOfCustody.CreatedByUser = await multi.ReadFirstOrDefaultAsync<User>();
                sample.ChainOfCustody.ModifiedByUser = await multi.ReadFirstOrDefaultAsync<User>();
            }

            sample.LaboratoryTest = await multi.ReadFirstOrDefaultAsync<LaboratoryTest>();
            sample.TestPropertyCategory = await multi.ReadFirstOrDefaultAsync<TestPropertyCategory>();
            sample.ReturnedBy = await multi.ReadFirstOrDefaultAsync<User>();
            sample.ReceivedBy = await multi.ReadFirstOrDefaultAsync<User>();
            sample.SampleHistories = (await multi.ReadAsync<SampleHistory>()).ToList();

            var historyUsers = (await multi.ReadAsync<User>()).ToList();
            var historyRoles = (await multi.ReadAsync<Role>()).ToList();

            if (sample.SampleHistories != null)
            {
                foreach (var history in sample.SampleHistories)
                {
                    history.User = historyUsers.FirstOrDefault(u => u.Id == history.UserId);
                    history.Role = historyRoles.FirstOrDefault(r => r.Id == history.RoleId);
                }
            }

            return sample;
        }

        public async Task<bool> ResubmitSample(Sample sample)
        {
            var existing = await _db.Samples.FirstOrDefaultAsync(s => s.SampleId == sample.SampleId);
            if (existing == null)
                return false;

            existing.ProductId = sample.ProductId;
            existing.TestPropertyCategoryId = sample.TestPropertyCategoryId;
            existing.SampleSource = sample.SampleSource;
            existing.Quantity = sample.Quantity;
            existing.Notes = sample.Notes;
            existing.IsReturned = false;
            existing.DateReturned = DateTime.Now;
            existing.StatusId = 7;

            _db.Samples.Update(existing);

            return true;
        }
    }
}
