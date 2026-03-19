using Domain.Constants;

namespace LIMS.Extensions
{
    public static class AuthorizationPolicies
    {
        public static IServiceCollection AddPermissionPolicies(this IServiceCollection services)
        {
            services.AddAuthorization(options =>
            {
                // User Permissions
                options.AddPolicy(Permissions.User.View,
                    policy => policy.RequireClaim("Permission", Permissions.User.View));
                options.AddPolicy(Permissions.User.Add,
                    policy => policy.RequireClaim("Permission", Permissions.User.Add));
                options.AddPolicy(Permissions.User.Edit,
                    policy => policy.RequireClaim("Permission", Permissions.User.Edit));
                options.AddPolicy(Permissions.User.Delete,
                    policy => policy.RequireClaim("Permission", Permissions.User.Delete));

                // Client Permissions
                options.AddPolicy(Permissions.Client.View,
                    policy => policy.RequireClaim("Permission", Permissions.Client.View));
                options.AddPolicy(Permissions.Client.Add,
                    policy => policy.RequireClaim("Permission", Permissions.Client.Add));
                options.AddPolicy(Permissions.Client.Edit,
                    policy => policy.RequireClaim("Permission", Permissions.Client.Edit));
                options.AddPolicy(Permissions.Client.Delete,
                    policy => policy.RequireClaim("Permission", Permissions.Client.Delete));

                // Laboratory Location Permissions
                options.AddPolicy(Permissions.Laboratory.View,
                    policy => policy.RequireClaim("Permission", Permissions.Laboratory.View));
                options.AddPolicy(Permissions.Laboratory.Add,
                    policy => policy.RequireClaim("Permission", Permissions.Laboratory.Add));
                options.AddPolicy(Permissions.Laboratory.Edit,
                    policy => policy.RequireClaim("Permission", Permissions.Laboratory.Edit));
                options.AddPolicy(Permissions.Laboratory.Delete,
                    policy => policy.RequireClaim("Permission", Permissions.Laboratory.Delete));

                // Product Permissions
                options.AddPolicy(Permissions.Product.View,
                    policy => policy.RequireClaim("Permission", Permissions.Product.View));
                options.AddPolicy(Permissions.Product.Add,
                    policy => policy.RequireClaim("Permission", Permissions.Product.Add));
                options.AddPolicy(Permissions.Product.Edit,
                    policy => policy.RequireClaim("Permission", Permissions.Product.Edit));
                options.AddPolicy(Permissions.Product.Delete,
                    policy => policy.RequireClaim("Permission", Permissions.Product.Delete));

                // Product Type Permissions
                options.AddPolicy(Permissions.ProductType.View,
                    policy => policy.RequireClaim("Permission", Permissions.ProductType.View));
                options.AddPolicy(Permissions.ProductType.Add,
                    policy => policy.RequireClaim("Permission", Permissions.ProductType.Add));
                options.AddPolicy(Permissions.ProductType.Edit,
                    policy => policy.RequireClaim("Permission", Permissions.ProductType.Edit));
                options.AddPolicy(Permissions.ProductType.Delete,
                    policy => policy.RequireClaim("Permission", Permissions.ProductType.Delete));

                // Test Property Permissions
                options.AddPolicy(Permissions.TestProperty.View,
                    policy => policy.RequireClaim("Permission", Permissions.TestProperty.View));
                options.AddPolicy(Permissions.TestProperty.Add,
                    policy => policy.RequireClaim("Permission", Permissions.TestProperty.Add));
                options.AddPolicy(Permissions.TestProperty.Edit,
                    policy => policy.RequireClaim("Permission", Permissions.TestProperty.Edit));
                options.AddPolicy(Permissions.TestProperty.Delete,
                    policy => policy.RequireClaim("Permission", Permissions.TestProperty.Delete));

                // Chain Of Custody Permissions
                options.AddPolicy(Permissions.ChainOfCustody.View,
                    policy => policy.RequireClaim("Permission", Permissions.ChainOfCustody.View));
                options.AddPolicy(Permissions.ChainOfCustody.Add,
                    policy => policy.RequireClaim("Permission", Permissions.ChainOfCustody.Add));
                options.AddPolicy(Permissions.ChainOfCustody.Edit,
                    policy => policy.RequireClaim("Permission", Permissions.ChainOfCustody.Edit));
                options.AddPolicy(Permissions.ChainOfCustody.Delete,
                    policy => policy.RequireClaim("Permission", Permissions.ChainOfCustody.Delete));

                // Sample Permissions
                options.AddPolicy(Permissions.Sample.View,
                    policy => policy.RequireClaim("Permission", Permissions.Sample.View));
                options.AddPolicy(Permissions.Sample.Add,
                    policy => policy.RequireClaim("Permission", Permissions.Sample.Add));
                options.AddPolicy(Permissions.Sample.Edit,
                    policy => policy.RequireClaim("Permission", Permissions.Sample.Edit));
                options.AddPolicy(Permissions.Sample.Delete,
                    policy => policy.RequireClaim("Permission", Permissions.Sample.Delete));

                // Laboratory Test Permissions
                options.AddPolicy(Permissions.LaboratoryTest.View,
                    policy => policy.RequireClaim("Permission", Permissions.LaboratoryTest.View));
                options.AddPolicy(Permissions.LaboratoryTest.Add,
                    policy => policy.RequireClaim("Permission", Permissions.LaboratoryTest.Add));
                options.AddPolicy(Permissions.LaboratoryTest.Edit,
                    policy => policy.RequireClaim("Permission", Permissions.LaboratoryTest.Edit));
                options.AddPolicy(Permissions.LaboratoryTest.Delete,
                    policy => policy.RequireClaim("Permission", Permissions.LaboratoryTest.Delete));

                // Inventory Item Permissions
                options.AddPolicy(Permissions.InventoryItem.View,
                    policy => policy.RequireClaim("Permission", Permissions.InventoryItem.View));
                options.AddPolicy(Permissions.InventoryItem.Add,
                    policy => policy.RequireClaim("Permission", Permissions.InventoryItem.Add));
                options.AddPolicy(Permissions.InventoryItem.Edit,
                    policy => policy.RequireClaim("Permission", Permissions.InventoryItem.Edit));
                options.AddPolicy(Permissions.InventoryItem.Delete,
                    policy => policy.RequireClaim("Permission", Permissions.InventoryItem.Delete));

                // Inventory Transaction Permissions
                options.AddPolicy(Permissions.InventoryTransaction.View,
                    policy => policy.RequireClaim("Permission", Permissions.InventoryTransaction.View));
                options.AddPolicy(Permissions.InventoryTransaction.Add,
                    policy => policy.RequireClaim("Permission", Permissions.InventoryTransaction.Add));
                options.AddPolicy(Permissions.InventoryTransaction.Edit,
                    policy => policy.RequireClaim("Permission", Permissions.InventoryTransaction.Edit));
                options.AddPolicy(Permissions.InventoryTransaction.Delete,
                    policy => policy.RequireClaim("Permission", Permissions.InventoryTransaction.Delete));

                // Equipment Permissions
                options.AddPolicy(Permissions.Equipment.View,
                    policy => policy.RequireClaim("Permission", Permissions.Equipment.View));
                options.AddPolicy(Permissions.Equipment.Add,
                    policy => policy.RequireClaim("Permission", Permissions.Equipment.Add));
                options.AddPolicy(Permissions.Equipment.Edit,
                    policy => policy.RequireClaim("Permission", Permissions.Equipment.Edit));
                options.AddPolicy(Permissions.Equipment.Delete,
                    policy => policy.RequireClaim("Permission", Permissions.Equipment.Delete));

                // Calibration Permissions
                options.AddPolicy(Permissions.Calibration.View,
                    policy => policy.RequireClaim("Permission", Permissions.Calibration.View));
                options.AddPolicy(Permissions.Calibration.Add,
                    policy => policy.RequireClaim("Permission", Permissions.Calibration.Add));
                options.AddPolicy(Permissions.Calibration.Edit,
                    policy => policy.RequireClaim("Permission", Permissions.Calibration.Edit));
                options.AddPolicy(Permissions.Calibration.Delete,
                    policy => policy.RequireClaim("Permission", Permissions.Calibration.Delete));

                // Product Type Template Permissions
                options.AddPolicy(Permissions.ProductTypeTemplate.View,
                    policy => policy.RequireClaim("Permission", Permissions.ProductTypeTemplate.View));
                options.AddPolicy(Permissions.ProductTypeTemplate.Add,
                    policy => policy.RequireClaim("Permission", Permissions.ProductTypeTemplate.Add));
                options.AddPolicy(Permissions.ProductTypeTemplate.Edit,
                    policy => policy.RequireClaim("Permission", Permissions.ProductTypeTemplate.Edit));
                options.AddPolicy(Permissions.ProductTypeTemplate.Delete,
                    policy => policy.RequireClaim("Permission", Permissions.ProductTypeTemplate.Delete));
            });

            return services;
        }
    }
}
