using Data_Access.Seeder;
using Domain.Entities;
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
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {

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


        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            #region Seed Data
            RoleSeeder.SeedRoles(builder);
            SampleStatusSeeder.SeedSampleStatus(builder);
            ProductTypeSeeder.SeedProductTypes(builder);
            #endregion

            builder.Entity<IdentityUserRole<int>>()
                .HasOne<User>()
                .WithMany()
                .HasForeignKey(ur => ur.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<IdentityUserRole<int>>()
                .HasOne<Role>()
                .WithMany()
                .HasForeignKey(ur => ur.RoleId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<User>().Property(u => u.Id).ValueGeneratedOnAdd();
            builder.Entity<Role>().Property(r => r.Id).ValueGeneratedOnAdd();
            builder.Entity<Client>().Property(c => c.ClientId).ValueGeneratedOnAdd();
            builder.Entity<LabLocation>().Property(l => l.LabLocationId).ValueGeneratedOnAdd();
            builder.Entity<Product>().Property(p => p.ProductId).ValueGeneratedOnAdd();
            builder.Entity<ChainOfCustody>().Property(c => c.COCId).ValueGeneratedOnAdd();
            builder.Entity<SampleStatus>().Property(s => s.StatusId).ValueGeneratedOnAdd();
            builder.Entity<LaboratoryTest>().Property(l => l.LabTestId).ValueGeneratedOnAdd();
            builder.Entity<TestResult>().Property(t => t.ResultId).ValueGeneratedOnAdd();

            builder.Entity<RoleModuleAccess>()
                .HasKey(rm => new { rm.RoleId, rm.ModuleId });

            builder.Entity<RoleModuleAccess>()
                .HasOne(rm => rm.Role)
                .WithMany(r => r.RoleModulesAccess)
                .HasForeignKey(rm => rm.RoleId);

            builder.Entity<RoleModuleAccess>()
                .HasOne(rm => rm.Module)
                .WithMany(m => m.RoleModulesAccess)
                .HasForeignKey(rm => rm.ModuleId);

            builder.Entity<Log>()
                .HasOne(l => l.User)
                .WithMany()
                .HasForeignKey(l => l.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Product>()
                 .HasOne(p => p.ProductType)
                 .WithMany()
                 .HasForeignKey(p => p.ProductTypeId)
                 .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<ChainOfCustody>(entity =>
            {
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
            });

            builder.Entity<LaboratoryTest>(entity =>
            {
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
            });
        }
    }
}