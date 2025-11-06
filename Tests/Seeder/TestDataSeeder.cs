using Data_Access.DbContext;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tests.Data;

namespace Tests.Seeder
{
    public static class TestDataSeeder
    {
        public static async Task SeedCalibrationsAsync(ApplicationDbContext dbContext)
        {
            if (!dbContext.Calibrations.Any())
            {
                var calibrations = CalibrationData.GetCalibrations();
                await dbContext.Calibrations.AddRangeAsync(calibrations);
                await dbContext.SaveChangesAsync();
            }
        }

        public static async Task SeedChainOfCustodiesAsync(ApplicationDbContext dbContext)
        {
            if (!dbContext.ChainOfCustodies.Any())
            {
                var chainOfCustodies = ChainOfCustodyData.GetCOCs();
                await dbContext.ChainOfCustodies.AddRangeAsync(chainOfCustodies);
                await dbContext.SaveChangesAsync();
            }
        }

        public static async Task SeedClientsAsync(ApplicationDbContext dbContext)
        {
            if (!dbContext.Clients.Any())
            {
                var clients = ClientData.GetClients();
                await dbContext.Clients.AddRangeAsync(clients);
                await dbContext.SaveChangesAsync();
            }
        }

        public static async Task SeedEquipmentsAsync(ApplicationDbContext dbContext)
        {
            if (!dbContext.Equipments.Any())
            {
                var equipments = EquipmentData.GetEquipments();
                await dbContext.Equipments.AddRangeAsync(equipments);
                await dbContext.SaveChangesAsync();
            }
        }

        public static async Task SeedInventoryItemCategoriesAsync(ApplicationDbContext dbContext)
        {
            if (!dbContext.InventoryItemCategories.Any())
            {
                var categories = InventoryItemCategoryData.GetCategories();
                await dbContext.InventoryItemCategories.AddRangeAsync(categories);
                await dbContext.SaveChangesAsync();
            }
        }

        public static async Task SeedInventoryItemsAsync(ApplicationDbContext dbContext)
        {
            if (!dbContext.InventoryItems.Any())
            {
                var items = InventoryItemData.GetItems();
                await dbContext.InventoryItems.AddRangeAsync(items);
                await dbContext.SaveChangesAsync();
            }
        }

        public static async Task SeedInventoryTransactionsAsync(ApplicationDbContext dbContext)
        {
            if (!dbContext.InventoryTransactions.Any())
            {
                var transactions = InventoryTransactionData.GetTransactions();
                await dbContext.InventoryTransactions.AddRangeAsync(transactions);
                await dbContext.SaveChangesAsync();
            }
        }

        public static async Task SeedLabLocationsAsync(ApplicationDbContext dbContext)
        {
            if (!dbContext.LabLocations.Any())
            {
                var labLocations = LabLocationData.GetLabs();
                await dbContext.LabLocations.AddRangeAsync(labLocations);
                await dbContext.SaveChangesAsync();
            }
        }

        public static async Task SeedLaboratoryTestsAsync(ApplicationDbContext dbContext)
        {
            if (!dbContext.LaboratoryTests.Any())
            {
                var tests = LaboratoryTestsData.GetLabTests();
                await dbContext.LaboratoryTests.AddRangeAsync(tests);
                await dbContext.SaveChangesAsync();
            }
        }

        public static async Task SeedProductsAsync(ApplicationDbContext dbContext)
        {
            if (!dbContext.Products.Any())
            {
                var products = ProductData.GetProducts();
                await dbContext.Products.AddRangeAsync(products);
                await dbContext.SaveChangesAsync();
            }
        }

        public static async Task SeedProductTypesAsync(ApplicationDbContext dbContext)
        {
            if (!dbContext.ProductTypes.Any())
            {
                var types = ProductTypeData.GetProductTypes();
                await dbContext.ProductTypes.AddRangeAsync(types);
                await dbContext.SaveChangesAsync();
            }
        }

        public static async Task SeedProductTypeTemplatesAsync(ApplicationDbContext dbContext)
        {
            if (!dbContext.ProductTypeTemplates.Any())
            {
                var templates = ProductTypeTemplateData.GetTemplates();
                await dbContext.ProductTypeTemplates.AddRangeAsync(templates);
                await dbContext.SaveChangesAsync();
            }
        }

        public static async Task SeedRolesAsync(ApplicationDbContext dbContext)
        {
            if (!dbContext.Roles.Any())
            {
                var roles = RoleData.GetRoles();
                await dbContext.Roles.AddRangeAsync(roles);
                await dbContext.SaveChangesAsync();
            }
        }

        public static async Task SeedRequiredTestsAsync(ApplicationDbContext dbContext)
        {
            if (!dbContext.RequiredTests.Any())
            {
                var tests = RequiredTestsData.GetRequiredTests();
                await dbContext.RequiredTests.AddRangeAsync(tests);
                await dbContext.SaveChangesAsync();
            }
        }

        public static async Task SeedSamplesAsync(ApplicationDbContext dbContext)
        {
            if (!dbContext.Samples.Any())
            {
                var samples = SampleData.GetSamples();
                await dbContext.Samples.AddRangeAsync(samples);
                await dbContext.SaveChangesAsync();
            }
        }

        public static async Task SeedSampleStatusesAsync(ApplicationDbContext dbContext)
        {
            if (!dbContext.SampleStatuses.Any())
            {
                var statuses = SampleStatusesData.GetStatus();
                await dbContext.SampleStatuses.AddRangeAsync(statuses);
                await dbContext.SaveChangesAsync();
            }
        }

        public static async Task SeedTestPropertiesAsync(ApplicationDbContext dbContext)
        {
            if (!dbContext.TestProperties.Any())
            {
                var properties = TestPropertiesData.GetProperties();
                await dbContext.TestProperties.AddRangeAsync(properties);
                await dbContext.SaveChangesAsync();
            }
        }

        public static async Task SeedTestResultsAsync(ApplicationDbContext dbContext)
        {
            if (!dbContext.TestResults.Any())
            {
                var results = TestResultsData.GetResults();
                await dbContext.TestResults.AddRangeAsync(results);
                await dbContext.SaveChangesAsync();
            }
        }

        public static async Task SeedUsersAsync(ApplicationDbContext dbContext)
        {
            if (!dbContext.Users.Any())
            {
                var users = UserData.GetUsers();
                await dbContext.Users.AddRangeAsync(users);
                await dbContext.SaveChangesAsync();
            }
        }
    }
}
