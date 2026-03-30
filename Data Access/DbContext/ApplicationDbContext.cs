using Common.Helpers;
using Data_Access.Seeder;
using Domain.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace Data_Access.DbContext
{

    public class ApplicationDbContext : IdentityDbContext<User, Role, int>
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options, IHttpContextAccessor httpContextAccessor) : base(options)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public DbSet<Client> Clients { get; set; }
        public DbSet<LabLocation> LabLocations { get; set; }
        public DbSet<RoleModuleAccess> RoleModulesAccess { get; set; }
        public DbSet<Module> Modules { get; set; }
        public DbSet<Log> Logs { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<ProductType> ProductTypes { get; set; }
        public DbSet<ChainOfCustody> ChainOfCustodies { get; set; }
        public DbSet<Sample> Samples { get; set; }
        public DbSet<SampleStatus> SampleStatuses { get; set; }
        public DbSet<LaboratoryTest> LaboratoryTests { get; set; }
        public DbSet<TestResult> TestResults { get; set; }
        public DbSet<InventoryItemCategory> InventoryItemCategories { get; set; }
        public DbSet<InventoryItem> InventoryItems { get; set; }
        public DbSet<InventoryTransaction> InventoryTransactions { get; set; }
        public DbSet<EquipmentStatus> EquipmentStatuses { get; set; }
        public DbSet<Equipment> Equipments { get; set; }
        public DbSet<Calibration> Calibrations { get; set; }
        public DbSet<TestProperty> TestProperties { get; set; }
        public DbSet<ProductTypeTemplate> ProductTypeTemplates { get; set; }
        public DbSet<RequiredTest> RequiredTests { get; set; }
        public DbSet<UnitOfMeasure> UnitOfMeasures { get; set; }
        public DbSet<TestPropertyCategory> TestPropertyCategories { get; set; }
        public DbSet<TestPropertyMethod> TestPropertyMethods { get; set; }
        public DbSet<SampleHistory> SampleHistories { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            #region Seed Data
            RoleSeeder.SeedRoles(builder);
            SampleStatusSeeder.SeedSampleStatus(builder);
            ProductTypeSeeder.SeedProductTypes(builder);
            InventoryItemCategorySeeder.SeedInventoryItemCategories(builder);
            LabLocationsSeeder.SeedLabLocations(builder);
            EquipmentStatusSeeder.SeedEquipmentStatus(builder);
            TestPropertySeeder.SeedTestProperty(builder);
            TestPropertyMethodSeeder.SeedTestPropertyMethod(builder);
            TestPropertyCategorySeeder.SeedTestPropertyCategory(builder);
            UnitOfMeasuresSeeder.SeedUnitOfMeasures(builder);
            ProductSeeder.SeedProducts(builder);
            #endregion

            #region Identity
            builder.Entity<User>().Property(u => u.Id).ValueGeneratedOnAdd();
            builder.Entity<Role>().Property(r => r.Id).ValueGeneratedOnAdd();

            builder.Entity<IdentityUserRole<int>>(entity =>
            {
                entity.HasOne<User>()
                    .WithMany()
                    .HasForeignKey(ur => ur.UserId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne<Role>()
                    .WithMany()
                    .HasForeignKey(ur => ur.RoleId)
                    .OnDelete(DeleteBehavior.Restrict);
            });
            #endregion

            #region RoleModuleAccess
            builder.Entity<RoleModuleAccess>(entity =>
            {
                entity.HasKey(rm => new { rm.RoleId, rm.ModuleId });

                entity.HasOne(rm => rm.Role)
                    .WithMany(r => r.RoleModulesAccess)
                    .HasForeignKey(rm => rm.RoleId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(rm => rm.Module)
                    .WithMany(m => m.RoleModulesAccess)
                    .HasForeignKey(rm => rm.ModuleId)
                    .OnDelete(DeleteBehavior.Restrict);
            });
            #endregion

            #region Log
            builder.Entity<Log>()
                .HasOne(l => l.User)
                .WithMany()
                .HasForeignKey(l => l.UserId)
                .OnDelete(DeleteBehavior.Restrict);
            #endregion

            #region SampleHistory
            builder.Entity<SampleHistory>(entity =>
            {
                entity.HasOne(s => s.User)
                    .WithMany()
                    .HasForeignKey(s => s.UserId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(s => s.Role)
                    .WithMany()
                    .HasForeignKey(s => s.RoleId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(s => s.Sample)
                    .WithMany()
                    .HasForeignKey(s => s.SampleId)
                    .OnDelete(DeleteBehavior.Restrict);


                entity.HasOne(s => s.LaboratoryTest)
                      .WithMany()
                      .HasForeignKey(s => s.LabTestId)
                      .OnDelete(DeleteBehavior.Restrict);

            });
            #endregion

            #region Product
            builder.Entity<Product>(entity =>
            {
                entity.Property(p => p.ProductId)
                    .ValueGeneratedOnAdd();

                entity.HasOne(p => p.ProductType)
                    .WithMany()
                    .HasForeignKey(p => p.ProductTypeId)
                    .OnDelete(DeleteBehavior.Restrict);
            });
            #endregion

            #region ProductType
            builder.Entity<ProductType>(entity =>
            {
                entity.Property(p => p.ProductTypeId)
                    .ValueGeneratedOnAdd();

                entity.HasMany(e => e.ProductTypeTemplates)
                      .WithOne(e => e.ProductType)
                      .HasForeignKey(e => e.ProductTypeId)
                      .OnDelete(DeleteBehavior.Cascade);
            });
            #endregion

            #region Client
            builder.Entity<Client>().Property(c => c.ClientId).ValueGeneratedOnAdd();
            #endregion

            #region LabLocation
            builder.Entity<LabLocation>().Property(l => l.LabLocationId).ValueGeneratedOnAdd();
            #endregion

            #region UnitOfMeasure
            builder.Entity<UnitOfMeasure>().Property(u => u.UnitOfMeasureId).ValueGeneratedOnAdd();
            #endregion

            #region TestPropertyCategories
            builder.Entity<TestPropertyCategory>(entity =>
            {
                entity.Property(e => e.TestPropertyCategoryId)
                    .ValueGeneratedOnAdd();

                entity.HasOne(p => p.ProductType)
                    .WithMany()
                    .HasForeignKey(p => p.ProductTypeId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            #endregion

            #region TestPropertyMethods
            builder.Entity<TestPropertyMethod>(entity =>
            {
                entity.Property(e => e.TestPropertyMethodId)
                    .ValueGeneratedOnAdd();
            });
            #endregion

            #region ChainOfCustody
            builder.Entity<ChainOfCustody>(entity =>
            {
                entity.Property(c => c.COCId)
                    .ValueGeneratedOnAdd();

                entity.Property(e => e.IsActive)
                    .HasDefaultValue(true);

                entity.Property(e => e.CreatedDate)
                    .HasDefaultValueSql("GETUTCDATE()");

                entity.HasOne(c => c.Client)
                    .WithMany()
                    .HasForeignKey(c => c.ClientId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasMany(c => c.Samples)
                    .WithOne()
                    .HasForeignKey("COCId")
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(c => c.CreatedByUser)
                    .WithMany()
                    .HasForeignKey(c => c.CreatedBy)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(c => c.ModifiedByUser)
                    .WithMany()
                    .HasForeignKey(c => c.ModifiedBy)
                    .OnDelete(DeleteBehavior.Restrict);
            });
            #endregion

            #region Sample
            builder.Entity<Sample>(entity =>
            {
                entity.HasOne(s => s.ChainOfCustody)
                    .WithMany(c => c.Samples)
                    .HasForeignKey(s => s.COCId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(s => s.Product)
                    .WithMany()
                    .HasForeignKey(s => s.ProductId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(s => s.SampleStatus)
                    .WithMany()
                    .HasForeignKey(s => s.StatusId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(s => s.LaboratoryTest)
                    .WithOne(l => l.Sample)
                    .HasForeignKey<LaboratoryTest>(l => l.SampleId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(s => s.TestPropertyCategory)
                    .WithMany()
                    .HasForeignKey(s => s.TestPropertyCategoryId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(s => s.ReturnedBy)
                    .WithMany()
                    .HasForeignKey(s => s.ReturnedById)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(s => s.ReceivedBy)
                    .WithMany()
                    .HasForeignKey(s => s.ReceivedById)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(s => s.UOM)
                    .WithMany()
                    .HasForeignKey(s => s.UomId)
                    .OnDelete(DeleteBehavior.Restrict);
            });
            #endregion

            #region SmapleStatus
            builder.Entity<SampleStatus>().Property(s => s.StatusId).ValueGeneratedOnAdd();
            #endregion

            #region LaboratoryTest
            builder.Entity<LaboratoryTest>(entity =>
            {
                entity.Property(l => l.LabTestId)
                    .ValueGeneratedOnAdd();

                entity.Property(e => e.CreatedDate)
                    .HasDefaultValueSql("GETUTCDATE()");

                entity.Property(e => e.IsActive)
                    .HasDefaultValue(true);

                entity.HasOne(l => l.Sample)
                    .WithOne(s => s.LaboratoryTest)
                    .HasForeignKey<LaboratoryTest>(l => l.SampleId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(l => l.TestedBy)
                    .WithMany()
                    .HasForeignKey(l => l.TestedById)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(l => l.CertifiedBy)
                    .WithMany()
                    .HasForeignKey(l => l.CertifiedById)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(l => l.ApprovedBy)
                    .WithMany()
                    .HasForeignKey(l => l.ApprovedById)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(l => l.OICApprovedBy)
                    .WithMany()
                    .HasForeignKey(l => l.OICApprovedById)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(l => l.ReturnedBy)
                    .WithMany()
                    .HasForeignKey(l => l.ReturnedById)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasMany(e => e.TestResults)
                    .WithOne()
                    .HasForeignKey(tr => tr.LabTestId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(c => c.CreatedByUser)
                    .WithMany()
                    .HasForeignKey(c => c.CreatedBy)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(c => c.ModifiedByUser)
                    .WithMany()
                    .HasForeignKey(c => c.ModifiedBy)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(c => c.UOM)
                    .WithMany()
                    .HasForeignKey(c => c.UomId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(c => c.Equipment)
                    .WithMany()
                    .HasForeignKey(c => c.EquipmentId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(c => c.SampleStatus)
                    .WithMany()
                    .HasForeignKey(c => c.StatusId)
                    .OnDelete(DeleteBehavior.Restrict);

            });
            #endregion

            #region TestResult

            builder.Entity<TestResult>(entity =>
            {
                entity.Property(c => c.ResultId)
                    .ValueGeneratedOnAdd();

                entity.HasOne(c => c.TestProperty)
                    .WithMany()
                    .HasForeignKey(c => c.TestPropertyId)
                    .OnDelete(DeleteBehavior.Restrict);
            });
            #endregion

            #region InventoryItemCategory
            builder.Entity<InventoryItemCategory>().Property(c => c.CategoryId).ValueGeneratedOnAdd();
            #endregion

            #region InventoryItem
            builder.Entity<InventoryItem>(entity =>
            {
                entity.Property(i => i.ItemId)
                    .ValueGeneratedOnAdd();

                entity.Property(e => e.IsActive)
                    .HasDefaultValue(true);

                entity.HasOne(d => d.InventoryItemCategory)
                    .WithMany()
                    .HasForeignKey(d => d.CategoryId)
                    .OnDelete(DeleteBehavior.Restrict);
            });
            #endregion

            #region InventoryTransaction
            builder.Entity<InventoryTransaction>(entity =>
            {
                entity.Property(t => t.TransactionId)
                    .ValueGeneratedOnAdd();

                entity.Property(e => e.CreatedDate)
                    .HasDefaultValueSql("GETUTCDATE()");

                entity.Property(e => e.IsActive)
                    .HasDefaultValue(true);

                entity.HasOne(e => e.InventoryItem)
                    .WithMany(i => i.InventoryTransactions)
                    .HasForeignKey(e => e.ItemId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.LabLocation)
                    .WithMany()
                    .HasForeignKey(e => e.LabLocationId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.CreatedBy)
                    .WithMany()
                    .HasForeignKey(e => e.CreatedById)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.ModifiedBy)
                    .WithMany()
                    .HasForeignKey(e => e.ModifiedById)
                    .OnDelete(DeleteBehavior.Restrict)
                    .IsRequired(false);
            });
            #endregion

            #region Equipment
            builder.Entity<Equipment>(entity =>
            {
                entity.Property(e => e.EquipmentId)
                    .ValueGeneratedOnAdd();

                entity.Property(e => e.IsActive)
                    .HasDefaultValue(true);

                entity.HasOne(e => e.EquipmentStatus)
                    .WithMany()
                    .HasForeignKey(e => e.EquipStatusId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.LabLocation)
                    .WithMany()
                    .HasForeignKey(e => e.LabLocationId)
                    .OnDelete(DeleteBehavior.Restrict)
                    .IsRequired(false);

                entity.HasMany(e => e.Calibrations)
                    .WithOne(c => c.Equipment)
                    .HasForeignKey(c => c.EquipmentId)
                    .OnDelete(DeleteBehavior.Restrict);
            });
            #endregion

            #region Calibration
            builder.Entity<Calibration>(entity =>
            {
                entity.Property(e => e.CalibrationId)
                    .ValueGeneratedOnAdd();

                entity.Property(e => e.IsActive)
                    .HasDefaultValue(true);

                entity.Property(e => e.CreatedDate)
                    .HasDefaultValueSql("GETUTCDATE()");

                entity.HasOne(e => e.Equipment)
                    .WithMany()
                    .HasForeignKey(e => e.EquipmentId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.CreatedBy)
                    .WithMany()
                    .HasForeignKey(e => e.CreatedById)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.ModifiedfBy)
                    .WithMany()
                    .HasForeignKey(e => e.ModifiedById)
                    .OnDelete(DeleteBehavior.Restrict)
                    .IsRequired(false);
            });
            #endregion

            #region TestProperty
            builder.Entity<TestProperty>(entity =>
            {
                entity.Property(e => e.TestPropertyId)
                    .ValueGeneratedOnAdd();

                entity.HasMany<ProductTypeTemplate>()
                      .WithOne(e => e.TestProperty)
                      .HasForeignKey(e => e.TestPropertyId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(e => e.TestPropertyCategory)
                    .WithMany()
                    .HasForeignKey(e => e.TestPropertyCategoryId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.TestPropertyMethod)
                    .WithMany()
                    .HasForeignKey(e => e.TestPropertyMethodId)
                    .OnDelete(DeleteBehavior.Restrict);
            });
            #endregion

            #region ProductTypeTemplate
            builder.Entity<ProductTypeTemplate>(entity =>
            {
                entity.Property(e => e.ProductTypeTemplateId)
                    .ValueGeneratedOnAdd();

                entity.Property(e => e.RowNumber)
                      .IsRequired();

                entity.HasOne(e => e.ProductType)
                      .WithMany(e => e.ProductTypeTemplates)
                      .HasForeignKey(e => e.ProductTypeId);

                entity.HasOne(e => e.TestPropertyCategory)
                      .WithMany()
                      .HasForeignKey(e => e.TestPropertyCategoryId);

                entity.HasOne(e => e.TestProperty)
                      .WithMany()
                      .HasForeignKey(e => e.TestPropertyId);
            });
            #endregion

            #region RequiredTest
            builder.Entity<RequiredTest>().Property(t => t.TestId).ValueGeneratedOnAdd();
            #endregion
        }
        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            var userId = int.Parse(_httpContextAccessor.HttpContext?.User.GetUserId() ?? "0");

            foreach (var entry in ChangeTracker.Entries<BaseEntity>())
            {
                if (entry.State == EntityState.Added)
                {
                    entry.Entity.CreatedBy = userId;
                    entry.Entity.CreatedDate = DateTime.UtcNow;
                }
                else if (entry.State == EntityState.Modified)
                {
                    entry.Entity.ModifiedBy = userId;
                    entry.Entity.ModifiedDate = DateTime.UtcNow;
                }
            }

            return await base.SaveChangesAsync(cancellationToken);
        }
    }
}