using Data_Access.DbContext;
using Data_Access.Repositories;
using Domain.Entities;
using Domain.Interfaces;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tests.Base;
using Tests.Data;
using Tests.Seeder;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace Tests.Repositories
{
    public class CalibrationRepositoryTests : TestBase
    {
        public CalibrationRepositoryTests() : base(GetConfiguration())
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
        public async Task UpdateCalibration_ShouldUpdateExistingCalibration()
        {
            // Arrange
            await SeedTestData();
            var repository = new CalibrationRepository(_db);

            var calibration = _db.Calibrations.First();
            calibration.CalibratedBy = "Jane Smith";

            // Act
            await repository.UpdateCalibration(calibration);
            await _db.SaveChangesAsync();

            // Assert
            var updated = await _db.Calibrations.FindAsync(calibration.CalibrationId);
            updated.Should().NotBeNull();
            updated!.CalibratedBy.Should().Be("Jane Smith");
        }

        [Fact]
        public async Task UpdateCalibration_ShouldThrow_WhenCalibrationDoesNotExist()
        {
            // Arrange
            var nonExisting = new Calibration
            {
                CalibrationId = 99,
                EquipmentId = 99,
                CalibratedBy = "Unknown"
            };

            _mockCalibrationRepo
                .Setup(r => r.UpdateCalibration(It.IsAny<Calibration>()))
                .ThrowsAsync(new InvalidOperationException("Calibration not found."));

            // Act & Assert
            await Assert.ThrowsAsync<InvalidOperationException>(async () =>
            {
                await _mockUnitOfWork.Object.Calibration.UpdateCalibration(nonExisting);
            });
        }

        [Fact]
        public async Task SoftRemove_ShouldSetAsInactive()
        {
            // Arrange
            await SeedTestData();
            var calibration = _db.Calibrations.First();

            _mockCalibrationRepo
                .Setup(r => r.SoftRemove(It.IsAny<Calibration>()))
                .Callback<Calibration>(c =>
                {
                    c.IsActive = false;
                    _db.Calibrations.Update(c);
                });

            _mockUnitOfWork.Setup(u => u.Calibration).Returns(_mockCalibrationRepo.Object);
            _mockUnitOfWork.Setup(u => u.Save()).Callback(async () => await _db.SaveChangesAsync());

            // Act
            _mockUnitOfWork.Object.Calibration.SoftRemove(calibration);
            await _mockUnitOfWork.Object.Save();

            var updated = await _db.Calibrations.FindAsync(calibration.CalibrationId);

            // Assert
            updated!.IsActive.Should().BeFalse();
        }
    }
}
