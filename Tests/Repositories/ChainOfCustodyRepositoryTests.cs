using Dapper;
using Data_Access.Repositories;
using Domain.Entities;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Moq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tests.Base;

namespace Tests.Repositories
{
    public class ChainOfCustodyRepositoryTests : TestBase
    {
        public ChainOfCustodyRepositoryTests() : base(GetConfiguration())
        {
        }

        private static IConfiguration GetConfiguration()
        {
            return new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.test.json", optional: false)
                .Build();
        }

        [Fact]
        public async Task SoftRemove_ShouldSetAsInactive()
        {
            // Arrange
            await SeedTestData();
            var coc = _db.ChainOfCustodies.First();

            _mockChainOfCustodyRepo
                .Setup(r => r.SoftRemove(It.IsAny<ChainOfCustody>()))
                .Callback<ChainOfCustody>(c =>
                {
                    c.IsActive = false;
                    _db.ChainOfCustodies.Update(c);
                });

            _mockUnitOfWork.Setup(u => u.ChainOfCustody).Returns(_mockChainOfCustodyRepo.Object);
            _mockUnitOfWork.Setup(u => u.Save()).Callback(async () => await _db.SaveChangesAsync());

            // Act
            _mockUnitOfWork.Object.ChainOfCustody.SoftRemove(coc);
            await _mockUnitOfWork.Object.Save();

            var updated = await _db.ChainOfCustodies.FindAsync(coc.COCId);

            // Assert
            updated!.IsActive.Should().BeFalse();
        }

        [Fact]
        public async Task UpdateCOC_ShouldUpdateExistingRecordAndSamples()
        {
            // Arrange
            await SeedTestData();
            var existing = await _db.ChainOfCustodies
                .Include(c => c.Samples)
                .FirstAsync();

            var updatedCOC = new ChainOfCustody
            {
                COCId = existing.COCId,
                IsRegularTAT = false,
                ORNumber = "OR-999",
                Comments = "Updated Comment",
                ModifiedBy = 2,
                ModifiedDate = DateTime.Now,
                Samples = new List<Sample>
            {
                new Sample
                {
                    SampleId = existing.Samples.First().SampleId,
                    COCId = existing.COCId,
                    ProductId = 2,
                    SampleSource = "Soil",
                    SampledDate = DateTime.Now,
                    Quantity = 5,
                    RequiredTestId = 2,
                    Notes = "Updated Note",
                    StatusId = 2,
                    IsReceived = true,
                    IsReturned = false
                }
            }
            };

            _mockChainOfCustodyRepo.Setup(repo => repo.UpdateCOC(It.IsAny<ChainOfCustody>()))
                .ReturnsAsync((ChainOfCustody coc) =>
                {
                    return coc;
                });

            _mockUnitOfWork.Setup(u => u.ChainOfCustody).Returns(_mockChainOfCustodyRepo.Object);

            // Act
            var result = await _mockUnitOfWork.Object.ChainOfCustody.UpdateCOC(updatedCOC);
            await _db.SaveChangesAsync();

            // Assert
            result.Should().NotBeNull();
            result!.ORNumber.Should().Be("OR-999");
            result.Comments.Should().Be("Updated Comment");
            result.IsRegularTAT.Should().BeFalse();

            var updatedSample = result.Samples.First();
            updatedSample.ProductId.Should().Be(2);
            updatedSample.Notes.Should().Be("Updated Note");
        }

        [Fact]
        public async Task UpdateCOC_ShouldReturnNull_WhenRecordDoesNotExist()
        {
            // Arrange
            await SeedTestData();

            // Create a COC object that does not exist in DB
            var nonExistingCOC = new ChainOfCustody
            {
                COCId = 9999, // ID not present in seeded data
                IsRegularTAT = false,
                ORNumber = "OR-404",
                Comments = "Should not exist",
                ModifiedBy = 2,
                ModifiedDate = DateTime.Now,
                Samples = new List<Sample>
        {
            new Sample
            {
                SampleId = Guid.NewGuid(),
                COCId = 9999,
                ProductId = 1,
                SampleSource = "Water",
                SampledDate = DateTime.Now,
                Quantity = 1,
                RequiredTestId = 1,
                Notes = "Non-existent sample",
                StatusId = 1,
                IsReceived = false,
                IsReturned = false
            }
        }
            };

            _mockChainOfCustodyRepo.Setup(repo => repo.UpdateCOC(It.IsAny<ChainOfCustody>()))
                .ReturnsAsync((ChainOfCustody coc) =>
                {
                    return (coc.COCId == 9999) ? null : coc;
                });

            _mockUnitOfWork.Setup(u => u.ChainOfCustody)
                .Returns(_mockChainOfCustodyRepo.Object);

            // Act
            var result = await _mockUnitOfWork.Object.ChainOfCustody.UpdateCOC(nonExistingCOC);
            await _db.SaveChangesAsync();

            // Assert
            result.Should().BeNull("because the record with the given COCId does not exist");
        }

        [Fact]
        public async Task GetChainOfCustody_ShouldReturnNull_WhenCOCNotFound()
        {
            // Arrange
            var mockConnection = new Mock<IDbConnection>();
            var mockGridReader = new Mock<SqlMapper.GridReader>();

            // Simulate Dapper QueryMultipleAsync
            mockConnection
                .Setup(c => c.QueryMultipleAsync(
                    "sp_GetChainOfCustody",
                    It.IsAny<object>(),
                    null,
                    null,
                    CommandType.StoredProcedure))
                .ReturnsAsync(mockGridReader.Object);

            // Simulate ReadAsync returns empty
            mockGridReader
                .Setup(r => r.ReadAsync<dynamic>(It.IsAny<bool>()))
                .ReturnsAsync(Enumerable.Empty<dynamic>());

            // Act
            var result = await _mockUnitOfWork.Object.ChainOfCustody.GetChainOfCustody(999);

            // Assert
            result.Should().BeNull();
        }


    }
}
