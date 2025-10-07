using Common.Constants;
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
using System.Text;
using System.Threading.Tasks;

namespace Data_Access.Repositories
{
    public class InventoryItemCategoryRepository : Repository<InventoryItemCategory>, IInventoryItemCategoryRepository
    {
        private readonly ApplicationDbContext _db;
        private readonly string _connectionString;

        public InventoryItemCategoryRepository(ApplicationDbContext db, IConfiguration config) : base(db)
        {
            _db = db;
            _connectionString = config.GetConnectionString("ConnString") 
                ?? throw new InvalidOperationException("Connection string 'Default Connection' not found.");
        }

        public async Task<List<InventoryCategorySummary>> GetCategorySummaries()
        {
            using var conn = new SqlConnection(_connectionString);
            await conn.OpenAsync();

            if (conn.State == ConnectionState.Closed)
                await conn.OpenAsync();

            var result = await conn.QueryAsync<InventoryCategorySummary>(
                "dbo.sp_GetInventoryCategorySummaries",
                commandType: CommandType.StoredProcedure
            );
            return result.ToList();
        }
    }
}
