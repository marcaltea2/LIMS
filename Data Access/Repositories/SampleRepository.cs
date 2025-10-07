using Common.Helpers.Models;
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
            var existingSample = await _db.Samples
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
    }
}
