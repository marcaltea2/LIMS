using Common.Helpers;
using Common.Helpers.Models;
using Dapper;
using Data_Access.DbContext;
using Data_Access.Migrations;
using Domain.Entities;
using Domain.Interfaces;
using iText.Kernel.Pdf.Canvas.Parser.ClipperLib;
using Microsoft.AspNetCore.Http;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using static iText.StyledXmlParser.Jsoup.Select.Evaluator;

namespace Data_Access.Repositories
{
    public class LaboratoryTestRepository : Repository<LaboratoryTest>, ILaboratoryTestRepository
    {
        private readonly ApplicationDbContext _db;
        private readonly string _connectionString;

        public LaboratoryTestRepository(ApplicationDbContext db, IConfiguration config) : base(db)
        {
            _db = db;
            _connectionString = config.GetConnectionString("ConnString")
                ?? throw new InvalidOperationException("Connection string 'Default Connection' not found.");
        }

        public void SoftRemove(LaboratoryTest entity)
        {
            entity.IsActive = false;
            _db.LaboratoryTests.Update(entity);
        }

        public async Task<LaboratoryTest?> UpdateLabTest(LaboratoryTest entity)
        {
            var existingLabTest = await _db.LaboratoryTests
                    .Include(l => l.TestResults)
                    .Include(l => l.Sample)
                    .FirstOrDefaultAsync(l => l.LabTestId == entity.LabTestId);

            if (existingLabTest == null)
            {
                return null;
            }

            // Update scalar properties of LaboratoryTest
            existingLabTest.DateReceived = entity.DateReceived;
            existingLabTest.DateTested = entity.DateTested;
            existingLabTest.BargeNumber = entity.BargeNumber;
            existingLabTest.Remarks = entity.Remarks;
            existingLabTest.ModifiedBy = entity.ModifiedBy;
            existingLabTest.ModifiedDate = entity.ModifiedDate;
            existingLabTest.EquipmentId = entity.EquipmentId;
            existingLabTest.Quantity = entity.Quantity;
            existingLabTest.UomId = entity.UomId;

            existingLabTest.IsReturned = entity.IsReturned;
            existingLabTest.StatusId = entity.StatusId;

            existingLabTest.Sample.IsReturned = entity.Sample.IsReturned;
            existingLabTest.Sample.StatusId = entity.Sample.StatusId;

            existingLabTest.TestedById = entity.TestedById;
            existingLabTest.CertifiedById = entity.CertifiedById;
            existingLabTest.ApprovedById = entity.ApprovedById;

            existingLabTest.OICApprovedById = entity.OICApprovedById;
            existingLabTest.IsOICApproved = entity.IsOICApproved;

            await UpdateTestResultsAsync(existingLabTest, entity.TestResults?.ToList() ?? new List<TestResult>());

            return existingLabTest;
        }

        public async Task<bool> ReturnLabTest(int id, int userId, string userRole)
        {
            var existingLabTest = await _db.LaboratoryTests.Include(s => s.Sample)
                    .FirstOrDefaultAsync(l => l.LabTestId == id);

            if (existingLabTest == null)
                return false;

            existingLabTest.IsReturned = true;
            existingLabTest.StatusId = 6; // Sample returned lab test status

            existingLabTest.Sample.IsReturned = true;
            existingLabTest.Sample.StatusId = 6; // Sample Returned sample status

            existingLabTest.IsReturned = true;
            existingLabTest.ReturnedById = userId;

            existingLabTest.DateReturned = DateTime.UtcNow;

            if (userRole == RoleNames.Approver || userRole == RoleNames.OIC)
            {
                existingLabTest.IsCertified = false;
                existingLabTest.DateCertified = null;
            }

            return true;
        }

        public async Task<bool> CertifyLabTest(int id, int userId)
        {
            var existingLabTest = await _db.LaboratoryTests.Include(s => s.Sample)
                    .FirstOrDefaultAsync(l => l.LabTestId == id);

            if (existingLabTest == null)
                return false;

            existingLabTest.StatusId = 3; // For approval lab test status
            existingLabTest.Sample.StatusId = 3; // For approval sample status
            existingLabTest.IsCertified = true;
            existingLabTest.CertifiedById = userId;
            existingLabTest.DateCertified = DateTime.UtcNow;

            return true;
        }

        public async Task<bool> ApproveLabTest(int id, int userId)
        {
            var existingLabTest = await _db.LaboratoryTests.Include(s => s.Sample)
                    .FirstOrDefaultAsync(l => l.LabTestId == id);

            if (existingLabTest == null)
                return false;

            existingLabTest.StatusId = 4; // Approved lab test status
            existingLabTest.Sample.StatusId = 4; // Approved sample status
            existingLabTest.IsApproved = true;
            existingLabTest.ApprovedById = userId;
            existingLabTest.DateApproved = DateTime.UtcNow;

            return true;
        }

        public async Task<bool> OICApproveLabTest(int id, int userId)
        {
            var existingLabTest = await _db.LaboratoryTests.Include(s => s.Sample)
                    .FirstOrDefaultAsync(l => l.LabTestId == id);

            if (existingLabTest == null)
                return false;

            existingLabTest.StatusId = 4; // Approved lab test status
            existingLabTest.Sample.StatusId = 4; // Approved sample status

            existingLabTest.IsApproved = true;
            existingLabTest.ApprovedById = existingLabTest.ApprovedById;
            existingLabTest.DateApproved = DateTime.UtcNow;

            existingLabTest.IsOICApproved = true;
            existingLabTest.OICApprovedById = userId;
            existingLabTest.DateOICApproved = DateTime.UtcNow;

            return true;

        }

        public async Task<bool> AssignOICLabTest(int oicApproverId, int id, int userId)
        {
            var existingLabTest = await _db.LaboratoryTests.Include(s => s.Sample)
                    .FirstOrDefaultAsync(l => l.LabTestId == id);

            if (existingLabTest == null)
                return false;

            existingLabTest.OICApprovedById = oicApproverId;
            existingLabTest.ModifiedBy = userId;
            existingLabTest.ModifiedDate = DateTime.UtcNow;

            return true;
        }

        public async Task<bool> ArchiveLabTest(int id, int userId)
        {
            var existingLabTest = await _db.LaboratoryTests.Include(s => s.Sample)
                    .FirstOrDefaultAsync(l => l.LabTestId == id);

            if (existingLabTest == null)
                return false;

            existingLabTest.StatusId = 5; // Archived lab test status
            existingLabTest.Sample.StatusId = 5; // Archived sample status
            existingLabTest.IsArchived = true;
            existingLabTest.ModifiedBy = userId;
            existingLabTest.ModifiedDate = DateTime.UtcNow;

            return true;
        }

        public async Task<bool> ArchiveLabTests(List<int> ids, int userId)
        {
            if (ids == null || !ids.Any())
                return false;

            var tests = await _db.LaboratoryTests
                .Where(t => ids.Contains(t.LabTestId))
                .Include(s => s.Sample)
                .ToListAsync();

            var idList = string.Join(",", ids);

            if (!tests.Any())
                return false; 

            foreach (var test in tests)
            {
                test.StatusId = 5; // Archived lab test status
                test.Sample.StatusId = 5; // Archived sample status
                test.IsArchived = true;
                test.ModifiedBy = userId;
                test.ModifiedDate = DateTime.UtcNow; 
            }

            return true;
        }
        public async Task<bool> UnarchiveLabTest(int id, int userId)
        {
            var existingLabTest = await _db.LaboratoryTests.Include(s => s.Sample)
                    .FirstOrDefaultAsync(l => l.LabTestId == id);

            if (existingLabTest == null)
                return false;

            existingLabTest.StatusId = 4; // Unarchived lab test status
            existingLabTest.Sample.StatusId = 4; // Unarchived sample status
            existingLabTest.IsArchived = false;
            existingLabTest.ModifiedBy = userId;
            existingLabTest.ModifiedDate = DateTime.UtcNow;

            return true;
        }
        public async Task<bool> UnarchiveLabTests(List<int> ids, int userId)
        {
            if (ids == null || !ids.Any())
                return false;

            var tests = await _db.LaboratoryTests
                .Where(t => ids.Contains(t.LabTestId))
                .Include(s => s.Sample)
                .ToListAsync();

            var idList = string.Join(",", ids);

            if (!tests.Any())
                return false; 

            foreach (var test in tests)
            {
                test.StatusId = 4; // Unarchived lab test status
                test.Sample.StatusId = 4; // Unarchived sample status
                test.IsArchived = false;
                test.ModifiedBy = userId;
                test.ModifiedDate = DateTime.UtcNow; 
            }

            return true;
        }

        public async Task<ApproversImages> GetApproversImagesAsync(int id, bool isArchived)
        {
            using var conn = new SqlConnection(_connectionString);
            await conn.OpenAsync();

            using var multi = await conn.QueryMultipleAsync(
                "dbo.sp_GetApproversImages",
                new { Id = id, IsArchived = isArchived },
                commandType: CommandType.StoredProcedure
            );

            var approvers = await multi.ReadFirstOrDefaultAsync<ApproversImages>();
            if (approvers == null) return null;

            var users = (await multi.ReadAsync<UserImages>()).ToList();

            approvers.CertifiedBy = users.FirstOrDefault(u => approvers.CertifiedById.HasValue && u.Id == approvers.CertifiedById.Value);
            approvers.ApprovedBy = users.FirstOrDefault(u => approvers.ApprovedById.HasValue && u.Id == approvers.ApprovedById.Value);
            approvers.OICApprovedBy = users.FirstOrDefault(u => approvers.OICApprovedById.HasValue && u.Id == approvers.OICApprovedById.Value);
            approvers.TestedBy = users.FirstOrDefault(u => approvers.TestedById.HasValue && u.Id == approvers.TestedById.Value);

            return approvers;
        }

        public async Task<LaboratoryTest?> GetLaboratoryTest(int id, bool isArchived, bool includeUserImages)
        {
            using var conn = new SqlConnection(_connectionString);
            await conn.OpenAsync();

            using var multi = await conn.QueryMultipleAsync(
                "dbo.sp_GetLaboratoryTest",
                new { Id = id, IsArchived = isArchived, IncludeUserImages = includeUserImages },
                commandType: CommandType.StoredProcedure
            );

            var labTest = await multi.ReadFirstOrDefaultAsync<LaboratoryTest>();

            if (labTest == null) return null;

            var sample = await multi.ReadFirstOrDefaultAsync<Sample>();
            var product = await multi.ReadFirstOrDefaultAsync<Product>();
            var UomQuantity = await multi.ReadFirstOrDefaultAsync<UnitOfMeasure>();
            var equipment = await multi.ReadFirstOrDefaultAsync<Equipment>();
            var UomServiceHour = await multi.ReadFirstOrDefaultAsync<UnitOfMeasure>();
            var testProperties = (await multi.ReadAsync<TestProperty>()).ToList();
            var testPropertyCategory = await multi.ReadFirstOrDefaultAsync<TestPropertyCategory>();
            var testPropertyMethods = (await multi.ReadAsync<TestPropertyMethod>()).ToList();
            var chainOfCustody = await multi.ReadFirstOrDefaultAsync<ChainOfCustody>();
            var client = await multi.ReadFirstOrDefaultAsync<Client>();
            var users = (await multi.ReadAsync<User>()).ToList();
            var roles = (await multi.ReadAsync<Role>()).ToList();
            var testResults = (await multi.ReadAsync<TestResult>()).ToList();
            var sampleHistories = (await multi.ReadAsync<SampleHistory>()).ToList();


            if (sample != null)
            {
                sample.Product = product!;
                sample.UOM = UomQuantity;
                sample.TestPropertyCategory = testPropertyCategory;

                if (client != null)
                {
                    if (chainOfCustody != null)
                    {
                        chainOfCustody.Client = client;

                        chainOfCustody.CreatedByUser = users
                                .FirstOrDefault(u => u.Id == chainOfCustody.CreatedBy);

                        sample.ChainOfCustody = chainOfCustody;
                    }
                    else
                    {
                        sample.ChainOfCustody = new ChainOfCustody
                        {
                            Client = client
                        };
                    }
                }

                labTest.Sample = sample;
                labTest.Equipment = equipment;
                labTest.UOM = UomServiceHour;
            }

            if (testResults != null)
            {
                foreach (var prop in testProperties)
                {
                    prop.TestPropertyMethod = testPropertyMethods
                        .FirstOrDefault(m => m.TestPropertyMethodId == prop.TestPropertyMethodId);
                }

                foreach (var result in testResults)
                {
                    result.TestProperty = testProperties
                        .FirstOrDefault(p => p.TestPropertyId == result.TestPropertyId);
                }
            }

            if (sampleHistories != null)
            {
                foreach (var history in sampleHistories)
                {
                    history.User = users.FirstOrDefault(u => u.Id == history.UserId);
                    history.Role = roles.FirstOrDefault(r => r.Id == history.RoleId);
                }
            }

            labTest.CertifiedBy = users.FirstOrDefault(u => labTest.CertifiedById.HasValue && u.Id == labTest.CertifiedById.Value);
            labTest.ApprovedBy = users.FirstOrDefault(u => labTest.ApprovedById.HasValue && u.Id == labTest.ApprovedById.Value);
            labTest.OICApprovedBy = users.FirstOrDefault(u => labTest.OICApprovedById.HasValue && u.Id == labTest.OICApprovedById.Value);
            labTest.TestedBy = users.FirstOrDefault(u => labTest.TestedById.HasValue && u.Id == labTest.TestedById.Value);
            labTest.TestResults = testResults;
            labTest.Sample.SampleHistories = sampleHistories;
            return labTest;
        }

        public async Task<DashboardCounts> GetDashboardCount(int? userId, int? clientId, string role)
        {
            using var conn = new SqlConnection(_connectionString);
            await conn.OpenAsync();

            var result = await conn.QuerySingleAsync<DashboardCounts>(
                "dbo.sp_GetDashboardCounts",
                new { ClientId = clientId, UserId = userId, UserRole = role },
                commandType: CommandType.StoredProcedure);

            return result;
        }

        public async Task<string> GenerateLTRNumber(string labLocationCode, string productTypeCode)
        {
            var year = DateTime.UtcNow.Year;

            // Get the latest record for the same location, product type, and year
            var lastLTR = await _db.LaboratoryTests
                .Where(t => t.DateTested.Year == year
                            && t.LTRNumber.StartsWith($"{labLocationCode}-{year}-{productTypeCode}-"))
                .OrderByDescending(t => t.LabTestId)
                .Select(t => t.LTRNumber)
                .FirstOrDefaultAsync();

            int nextSeq = 1;

            if (!string.IsNullOrEmpty(lastLTR))
            {
                // Extract the last sequence part
                var parts = lastLTR.Split('-'); // e.g., ["LR", "2025", "L", "00001"]
                if (parts.Length == 4 && int.TryParse(parts[3], out int lastSeq))
                {
                    nextSeq = lastSeq + 1;
                }
            }

            // Format: {Location}-{Year}-{ProductType}-{Sequence:00001}
            var newLTR = $"{labLocationCode}-{year}-{productTypeCode}-{nextSeq:D5}";
            return newLTR;
        }

        private async Task UpdateTestResultsAsync(LaboratoryTest existingLabTest, List<TestResult> newTestResults)
        {
            var existingTestResults = existingLabTest.TestResults.ToList();
            var newTestResultIds = newTestResults.Where(r => r.ResultId != 0).Select(r => r.ResultId).ToList();
            var existingTestResultIds = existingTestResults.Select(r => r.ResultId).ToList();

            // DELETE - Remove test results that are not in the new list
            var testResultsToDelete = existingTestResults.Where(r => !newTestResultIds.Contains(r.ResultId)).ToList();
            if (testResultsToDelete.Any())
            {
                _db.TestResults.RemoveRange(testResultsToDelete);
            }

            // UPDATE - Update existing test results
            var testResultsToUpdate = newTestResults.Where(r => r.ResultId != 0 && existingTestResultIds.Contains(r.ResultId)).ToList();
            foreach (var updatedTestResult in testResultsToUpdate)
            {
                var existingTestResult = existingTestResults.First(r => r.ResultId == updatedTestResult.ResultId);

                // Update properties
                existingTestResult.TestPropertyId = updatedTestResult.TestPropertyId;
                existingTestResult.TestSpecification = updatedTestResult.TestSpecification;
                existingTestResult.Result = updatedTestResult.Result;
            }

            // ADD - Add new test result (those with empty id or not in existing list)
            var testResultsToAdd = newTestResults.Where(r => r.ResultId == 0 || !existingTestResultIds.Contains(r.ResultId)).ToList();
            foreach (var newTestResult in testResultsToAdd)
            {
                newTestResult.LabTestId = existingLabTest.LabTestId;
                await _db.TestResults.AddAsync(newTestResult);
            }
        }
    }
}
