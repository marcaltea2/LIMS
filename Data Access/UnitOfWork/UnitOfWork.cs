using Data_Access.DbContext;
using Data_Access.Repositories;
using Domain.Entities;
using Domain.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data_Access.UnitOfWork
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _db;
        private readonly IConfiguration _config;
        private readonly UserManager<User> _userManager;
        private readonly RoleManager<Role> _roleManager;
        private readonly SignInManager<User> _signInManager;

        public IAuthRepository Auth { get; private set; }
        public IUserRepository User { get; private set; }
        public IClientRepository Client { get; private set; }
        public IProductRepository Product { get; private set; }
        public IProductTypeRepository ProductType { get; private set; }
        public IChainOfCustodyRepository ChainOfCustody { get; private set; }
        public ISampleStatusRepository SampleStatus { get; private set; }
        public IRoleRepository Role { get; private set; }
        public ILabLocationRepository LabLocation { get; private set; }
        public ISampleRepository Sample { get; private set; }
        public ILaboratoryTestRepository LaboratoryTest { get; private set; }
        public IInventoryItemCategoryRepository InventoryItemCategory { get; private set; }
        public IInventoryItemRepository InventoryItem { get; private set; }
        public IActivityLoggerRepository ActivityLogger { get; set; }
        public IEquipmentStatusRepository EquipmentStatus { get; set; }
        public IEquipmentRepository Equipment { get; set; }
        public IInventoryTransactionRepository InventoryTransaction { get; set; }
        public ICalibrationRepository Calibration { get; set; }
        public ITestPropertyRepository TestProperty { get; set; }
        public IProductTypeTemplateRepository ProductTypeTemplate { get; set; }
        public IRequiredTestRepository RequiredTest { get; set; }
        public ITestPropertyMethodRepository TestPropertyMethod { get; set; }
        public ITestPropertyCategoryRepository TestPropertyCategory { get; set; }
        public IUnitOfMeasureRepository UnitOfMeasure { get; set; }
        public ISampleHistoryLoggerRepository SampleHistory { get; set; }

        public UnitOfWork(ApplicationDbContext db, 
                          IConfiguration config, 
                          UserManager<User> userManager,
                          RoleManager<Role> roleManager, 
                          SignInManager<User> signInManager, 
                          IActivityLoggerRepository activityLogger,
                          ISampleHistoryLoggerRepository sampleHistoryRepository)
        {
            _db = db;
            _config = config;

            _userManager = userManager;
            _roleManager = roleManager;
            _signInManager = signInManager;

            Auth = new AuthRepository(_signInManager, _userManager, _db);
            User = new UserRepository(_db, _userManager, _roleManager, _config);
            Client = new ClientRepository(_db);
            Product = new ProductRepository(_db);
            ProductType = new ProductTypeRepository(_db);
            ChainOfCustody = new ChainOfCustodyRepository(_db, _config);
            SampleStatus = new SampleStatusRepository(_db);
            Role = new RoleRepository(_db);
            LabLocation = new LabLocationRepository(_db);
            Sample = new SampleRepository(_db, _config);
            LaboratoryTest = new LaboratoryTestRepository(_db, _config);
            InventoryItemCategory = new InventoryItemCategoryRepository(_db, _config);
            InventoryItem = new InventoryItemRepository(_db);
            EquipmentStatus = new EquipmentStatusRepository(_db);
            Equipment = new EquipmentRepository(_db);
            InventoryTransaction = new InventoryTransactionRepository(_db);
            Calibration = new CalibrationRepository(_db);
            TestProperty = new TestPropertyRepository(_db);
            ProductTypeTemplate = new ProductTypeTemplateRepository(_db);
            RequiredTest = new RequiredTestRepository(_db);
            TestPropertyMethod = new TestPropertyMethodRepository(_db);
            TestPropertyCategory = new TestPropertyCategoryRepository(_db);
            UnitOfMeasure = new UnitOfMeasureRepository(_db);
            SampleHistory = sampleHistoryRepository;

            ActivityLogger = activityLogger;

            _signInManager = signInManager;
        }

        public async Task Save() => await _db.SaveChangesAsync();
    }
}
