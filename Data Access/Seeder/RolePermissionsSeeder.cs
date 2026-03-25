using Common.Helpers.Models;
using Domain.Constants;
using Domain.Entities;
using Microsoft.AspNetCore.Identity;
using System.Security.Claims;

namespace Data_Access.Seeder
{
    public static class RolePermissionsSeeder
    {
        public static async Task SeedAsync(RoleManager<Role> roleManager)
        {
            // Permission matrix config
            var rolePermissions = new Dictionary<string, List<string>>
            {
                { RoleNames.Admin, new List<string>
                    {
                        Permissions.User.View, Permissions.User.Add, Permissions.User.Edit, Permissions.User.Delete,
                        Permissions.Client.View, Permissions.Client.Add, Permissions.Client.Edit, Permissions.Client.Delete,
                        Permissions.Laboratory.View, Permissions.Laboratory.Add, Permissions.Laboratory.Edit, Permissions.Laboratory.Delete,
                        Permissions.Product.View, Permissions.Product.Add, Permissions.Product.Edit, Permissions.Product.Delete,
                        Permissions.ProductType.View, Permissions.ProductType.Add, Permissions.ProductType.Edit, Permissions.ProductType.Delete,
                        Permissions.TestProperty.View, Permissions.TestProperty.Add, Permissions.TestProperty.Edit, Permissions.TestProperty.Delete,
                        Permissions.LaboratoryTest.View,
                        Permissions.InventoryItem.View, Permissions.InventoryItem.Add, Permissions.InventoryItem.Edit, Permissions.InventoryItem.Delete,
                        Permissions.InventoryTransaction.View, Permissions.InventoryTransaction.Add, Permissions.InventoryTransaction.Edit, Permissions.InventoryTransaction.Delete,
                        Permissions.Equipment.View, Permissions.Equipment.Add, Permissions.Equipment.Edit, Permissions.Equipment.Delete,
                        Permissions.Calibration.View, Permissions.Calibration.Add, Permissions.Calibration.Edit, Permissions.Calibration.Delete,
                        Permissions.ProductTypeTemplate.View, Permissions.ProductTypeTemplate.Add, Permissions.ProductTypeTemplate.Edit, Permissions.ProductTypeTemplate.Delete,
                        Permissions.Sample.View,
                    }
                },
                { RoleNames.Client, new List<string>
                    {
                        Permissions.Client.View,
                        Permissions.Laboratory.View,
                        Permissions.Product.View,
                        Permissions.ProductType.View,
                        Permissions.ChainOfCustody.View, Permissions.ChainOfCustody.Add, Permissions.ChainOfCustody.Edit, Permissions.ChainOfCustody.Delete,
                        Permissions.Sample.View, Permissions.Sample.Edit,
                        Permissions.LaboratoryTest.View,
                        Permissions.ProductType.View,
                        Permissions.Product.View,
                        Permissions.TestProperty.View
                    }
                },
                { RoleNames.Tester, new List<string>
                    {
                        Permissions.ChainOfCustody.View,
                        Permissions.Sample.View, Permissions.Sample.Edit,
                        Permissions.LaboratoryTest.View, Permissions.LaboratoryTest.Add, Permissions.LaboratoryTest.Edit, Permissions.LaboratoryTest.Delete,
                        Permissions.InventoryItem.View, Permissions.InventoryItem.Add, Permissions.InventoryItem.Edit, Permissions.InventoryItem.Delete,
                        Permissions.InventoryTransaction.View, Permissions.InventoryTransaction.Add, Permissions.InventoryTransaction.Edit, Permissions.InventoryTransaction.Delete,
                        Permissions.Equipment.View, Permissions.Equipment.Add, Permissions.Equipment.Edit, Permissions.Equipment.Delete,
                        Permissions.Calibration.View, Permissions.Calibration.Add, Permissions.Calibration.Edit, Permissions.Calibration.Delete,
                        Permissions.TestProperty.View,
                        Permissions.Product.View, 
                        Permissions.ProductType.View, 


                }
                },
                { RoleNames.Certifier, new List<string>
                    {
                        Permissions.LaboratoryTest.View, Permissions.LaboratoryTest.Edit,
                        Permissions.InventoryItem.View, Permissions.InventoryItem.Add, Permissions.InventoryItem.Edit, Permissions.InventoryItem.Delete,
                        Permissions.InventoryTransaction.View, Permissions.InventoryTransaction.Add, Permissions.InventoryTransaction.Edit, Permissions.InventoryTransaction.Delete,
                        Permissions.Equipment.View, Permissions.Equipment.Add, Permissions.Equipment.Edit, Permissions.Equipment.Delete,
                        Permissions.Calibration.View, Permissions.Calibration.Add, Permissions.Calibration.Edit, Permissions.Calibration.Delete,
                        Permissions.TestProperty.View, Permissions.TestProperty.Add, Permissions.TestProperty.Edit, Permissions.TestProperty.Delete,
                        Permissions.Product.View, Permissions.Product.Add, Permissions.Product.Edit, Permissions.Product.Delete,
                        Permissions.ProductType.View, Permissions.ProductType.Add, Permissions.ProductType.Edit, Permissions.ProductType.Delete,
                        Permissions.TestProperty.View,
                        Permissions.Product.View, 
                        Permissions.ProductType.View, 
                        Permissions.Sample.View,
                    }
                },
                { RoleNames.Approver, new List<string>
                    {
                        Permissions.LaboratoryTest.View, Permissions.LaboratoryTest.Edit,
                        Permissions.InventoryItem.View, Permissions.InventoryItem.Add, Permissions.InventoryItem.Edit, Permissions.InventoryItem.Delete,
                        Permissions.InventoryTransaction.View, Permissions.InventoryTransaction.Add, Permissions.InventoryTransaction.Edit, Permissions.InventoryTransaction.Delete,
                        Permissions.Equipment.View, Permissions.Equipment.Add, Permissions.Equipment.Edit, Permissions.Equipment.Delete,
                        Permissions.Calibration.View, Permissions.Calibration.Add, Permissions.Calibration.Edit, Permissions.Calibration.Delete,
                        Permissions.TestProperty.View, Permissions.TestProperty.Add, Permissions.TestProperty.Edit, Permissions.TestProperty.Delete,
                        Permissions.Product.View, 
                        Permissions.ProductType.View, 
                        Permissions.Sample.View,
                    }
                },
                { RoleNames.OIC, new List<string>
                    {
                        Permissions.LaboratoryTest.View, Permissions.LaboratoryTest.Edit,
                        Permissions.InventoryItem.View, Permissions.InventoryItem.Add, Permissions.InventoryItem.Edit, Permissions.InventoryItem.Delete,
                        Permissions.InventoryTransaction.View, Permissions.InventoryTransaction.Add, Permissions.InventoryTransaction.Edit, Permissions.InventoryTransaction.Delete,
                        Permissions.Equipment.View, Permissions.Equipment.Add, Permissions.Equipment.Edit, Permissions.Equipment.Delete,
                        Permissions.Calibration.View, Permissions.Calibration.Add, Permissions.Calibration.Edit, Permissions.Calibration.Delete,
                        Permissions.TestProperty.View, Permissions.TestProperty.Add, Permissions.TestProperty.Edit, Permissions.TestProperty.Delete,
                        Permissions.Product.View,
                        Permissions.ProductType.View,
                        Permissions.Sample.View,
                    }
                }

            };

            foreach (var roleEntry in rolePermissions)
            {
                var role = await roleManager.FindByNameAsync(roleEntry.Key);
                foreach (var permission in roleEntry.Value)
                {
                    await AddPermission(roleManager, role!, permission);
                }
            }
        }

        private static async Task AddPermission(RoleManager<Role> roleManager,
                                                Role role, string permission)
        {
            var claims = await roleManager.GetClaimsAsync(role);
            if (!claims.Any(c => c.Type == "Permission" && c.Value == permission))
            {
                await roleManager.AddClaimAsync(role, new Claim("Permission", permission));
            }
        }
    }
}
