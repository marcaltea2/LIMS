using Data_Access.DbContext;
using Data_Access.Repositories;
using Domain.Entities;
using Domain.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tests.Data;
using Tests.Seeder;
using static Org.BouncyCastle.Math.EC.ECCurve;

namespace Tests.Base
{
    public abstract class TestBase : IDisposable
    {
        protected readonly ApplicationDbContext _db;

        // Mocks
        protected readonly Mock<IUnitOfWork> _mockUnitOfWork;
        protected readonly Mock<ICalibrationRepository> _mockCalibrationRepo;
        protected readonly Mock<IChainOfCustodyRepository> _mockChainOfCustodyRepo;

        private readonly string _connectionString;
        protected readonly IConfiguration _config;
        protected readonly ChainOfCustodyRepository _chainOfCustodyRepository;

        protected TestBase(IConfiguration config)
        {
            var _dbOptions = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            _db = new ApplicationDbContext(_dbOptions);
            _db.Database.EnsureCreated();

            _config = config;
            _connectionString = config.GetConnectionString("ConnString")!;
            _chainOfCustodyRepository = new ChainOfCustodyRepository(_db, _config);

            // Setup Mocks
            _mockUnitOfWork = new Mock<IUnitOfWork>();
            _mockCalibrationRepo = new Mock<ICalibrationRepository>();
            _mockChainOfCustodyRepo = new Mock<IChainOfCustodyRepository>();

            // Connect UnitOfWork mock with the repo mock
            _mockUnitOfWork.Setup(u => u.Calibration).Returns(_mockCalibrationRepo.Object);
            _mockUnitOfWork.Setup(u => u.ChainOfCustody).Returns(_mockChainOfCustodyRepo.Object);
        }

        public void Dispose()
        {
            _db.Database.EnsureDeleted();
            _db.Dispose();
        }

        protected async Task SeedTestData()
        {
            await TestDataSeeder.SeedCalibrationsAsync(_db);
            await TestDataSeeder.SeedChainOfCustodiesAsync(_db);
            await TestDataSeeder.SeedClientsAsync(_db);
            await TestDataSeeder.SeedEquipmentsAsync(_db);
            await TestDataSeeder.SeedInventoryItemCategoriesAsync(_db);
            await TestDataSeeder.SeedInventoryItemsAsync(_db);
            await TestDataSeeder.SeedInventoryTransactionsAsync(_db);
            await TestDataSeeder.SeedLabLocationsAsync(_db);
            await TestDataSeeder.SeedLaboratoryTestsAsync(_db);
            await TestDataSeeder.SeedProductsAsync(_db);
            await TestDataSeeder.SeedProductTypesAsync(_db);
            await TestDataSeeder.SeedProductTypeTemplatesAsync(_db);
            await TestDataSeeder.SeedRequiredTestsAsync(_db);
            await TestDataSeeder.SeedRolesAsync(_db);
            await TestDataSeeder.SeedSamplesAsync(_db);
            await TestDataSeeder.SeedSampleStatusesAsync(_db);
            await TestDataSeeder.SeedTestPropertiesAsync(_db);
            await TestDataSeeder.SeedTestResultsAsync(_db);
            await TestDataSeeder.SeedUsersAsync(_db);
        }
    }
}
