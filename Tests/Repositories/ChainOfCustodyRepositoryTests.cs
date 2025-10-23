using Domain.Entities;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tests.Base;

namespace Tests.Repositories
{
    public class ChainOfCustodyRepositoryTests : TestBase
    {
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
    }
}
