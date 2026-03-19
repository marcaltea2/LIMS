using Applications.Interfaces;
using Applications.Mappings;
using Applications.Services;
using Data_Access.Identity;
using Data_Access.Repositories;
using Data_Access.UnitOfWork;
using Domain.Entities;
using Domain.Interfaces;
using Microsoft.AspNetCore.Identity;

namespace LIMS.Extensions
{
    public static class Dependencies
    {
        public static void InjectDependencies(IServiceCollection services)
        {
            services.AddHttpContextAccessor();

            services.AddControllers()
                .AddJsonOptions(options =>
                {
                    options.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
                });

            services.AddSingleton(TimeProvider.System);

            services.AddScoped<IAuthService, AuthService>();

            services.AddScoped<IUserClaimsPrincipalFactory<User>, ApplicationClaimsPrincipalFactory>();

            services.AddScoped<IAzureADService, AzureADService>();
            services.AddScoped<ITokenService, TokenService>();

            services.AddScoped<IUserService, UserService>();

            services.AddScoped<IActivityLoggerRepository, ActivityLoggerRepository>();
            services.AddScoped<ISampleHistoryLoggerRepository, SampleHistoryLoggerRepository>();
            services.AddScoped<IActivityLoggerService, ActivityLoggerService>();
            services.AddScoped<IClientService, ClientService>();
            services.AddScoped<IProductService, ProductService>();
            services.AddScoped<IProductTypeService, ProductTypeService>();
            services.AddScoped<IChainOfCustodyService, ChainOfCustodyService>();
            services.AddScoped<IRoleService, RoleService>();
            services.AddScoped<ILabLocationService, LabLocationService>();
            services.AddScoped<ISampleService, SampleService>();
            services.AddScoped<ISampleStatusService, SampleStatusService>();
            services.AddScoped<ILaboratoryTestService, LaboratoryTestService>();
            services.AddScoped<IInventoryItemCategoryService, InventoryItemCategoryService>();
            services.AddScoped<IInventoryItemService, InventoryItemService>();
            services.AddScoped<IInventoryTransactionService, InventoryTransactionService>();
            services.AddScoped<IEquipmentStatusService, EquipmentStatusService>();
            services.AddScoped<IEquipmentService, EquipmentService>();
            services.AddScoped<ICalibrationService, CalibrationService>();
            services.AddScoped<ITestPropertyService, TestPropertyService>();
            services.AddScoped<IProductTypeTemplateService, ProductTypeTemplateService>();
            services.AddScoped<IRequiredTestService, RequiredTestService>();
            services.AddScoped<IFileStorageService, LocalFileStorageService>();
            services.AddScoped<ITestPropertyMethodService, TestPropertyMethodService>();
            services.AddScoped<ITestPropertyCategoryService, TestPropertyCategoryService>();
            services.AddScoped<IUnitOfMeasureService, UnitOfMeasureService>();
            services.AddScoped<ISampleHistoryLoggerService, SampleHistoryLoggerService>();

            services.AddScoped<IReportService, ReportService>();
            services.AddTransient<IEmailService, EmailService>();

            services.AddScoped<IUnitOfWork, UnitOfWork>();

            //services.AddAutoMapper(typeof(MappingProfile));
            services.AddAutoMapper(cfg =>
            {
                cfg.AddProfile<MappingProfile>();
            });
        }
    }
}
