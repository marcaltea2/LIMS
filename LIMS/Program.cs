using Applications.Interfaces;
using Common.Helpers.Models;
using Data_Access.DbContext;
using Data_Access.Seeder;
using Domain.Entities;
using LIMS.Extensions;
using LIMS.Middlewares;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Web;
using Microsoft.Identity.Web.TokenCacheProviders.InMemory;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
#region Azure AD + Identity
//builder.Services
//    .AddAuthentication(options =>
//    {
//        options.DefaultScheme = "Identity.Application"; // For local login
//        options.DefaultChallengeScheme = OpenIdConnectDefaults.AuthenticationScheme; // For Azure AD
//    })
//    //.AddCookie("Identity.Application") // Local Identity login
//    .AddMicrosoftIdentityWebApp(builder.Configuration.GetSection("AzureAd"))
//    .EnableTokenAcquisitionToCallDownstreamApi()
//    .AddInMemoryTokenCaches();

//// Azure AD OnTokenValidated event
//builder.Services.Configure<OpenIdConnectOptions>(
//    OpenIdConnectDefaults.AuthenticationScheme,
//    options =>
//    {
//        // Redirect after logging out of Azure AD
//        options.SignedOutRedirectUri = "/Account/Login";

//        options.Events.OnTokenValidated = async context =>
//        {
//            var azureLoginService = context.HttpContext.RequestServices.GetRequiredService<IAuthService>();

//            var success = await azureLoginService.SignInAzureUser(context.Principal!, context.HttpContext);
//            if (!success)
//            {
//                context.Response.Redirect("/Account/Login?error=NotRegistered");
//                context.HandleResponse();
//            }
//            else
//            {
//                context.Response.Redirect("/Dashboard/Index");
//                context.HandleResponse();
//            }
//        };
//    });


//// Using only Azure AD for authentication
//builder.Services.AddAuthentication(OpenIdConnectDefaults.AuthenticationScheme)
//    .AddMicrosoftIdentityWebApp(builder.Configuration.GetSection("AzureAd"))
//    .EnableTokenAcquisitionToCallDownstreamApi()
//    .AddInMemoryTokenCaches();

//// Azure AD OnTokenValidated event
//builder.Services.Configure<OpenIdConnectOptions>(
//    OpenIdConnectDefaults.AuthenticationScheme,
//    options =>
//    {
//        options.SignedOutRedirectUri = "/Account/Login";

//        options.Events.OnTokenValidated = async context =>
//        {
//            var azureLoginService = context.HttpContext.RequestServices.GetRequiredService<IAuthService>();

//            var success = await azureLoginService.SignInAzureUser(context.Principal!, context.HttpContext);
//            if (!success)
//            {
//                context.Response.Redirect("/Account/Login?error=NotRegistered");
//                context.HandleResponse();
//            }
//        };
//    });

//builder.Services.AddAuthentication(OpenIdConnectDefaults.AuthenticationScheme)
//    .AddMicrosoftIdentityWebApp(builder.Configuration.GetSection("AzureAd"))
//    .EnableTokenAcquisitionToCallDownstreamApi(new[] { "user.read" })
//    .AddInMemoryTokenCaches(); // or .AddDistributedTokenCaches() if you prefer

builder.Services.AddMicrosoftIdentityWebAppAuthentication(builder.Configuration)
                .EnableTokenAcquisitionToCallDownstreamApi(new[] { "user.read" })
                .AddDistributedTokenCaches();

// Configure OpenIdConnect events
builder.Services.Configure<OpenIdConnectOptions>(
    OpenIdConnectDefaults.AuthenticationScheme,
    options =>
    {
        options.SignedOutRedirectUri = "/Account/Login";

        options.Events.OnTokenValidated = async context =>
        {
            //var azureLoginService = context.HttpContext.RequestServices
            //    .GetRequiredService<IAuthService>();

            //var success = await azureLoginService.SignInAzureUser(
            //    context.Principal!,
            //    context.HttpContext
            //);

            //if (!success)
            //{
            //    context.Response.Redirect("/Account/Login?error=NotRegistered");
            //    context.HandleResponse();
            //}

            var azureLoginService = context.HttpContext.RequestServices.GetRequiredService<IAuthService>();
            var success = await azureLoginService.SignInAzureUser(context.Principal!, context.HttpContext);

            if (!success)
            {
                context.Response.Redirect("/Account/Login?error=NotRegistered");
                context.HandleResponse();
            }
        };
    });
#endregion

#region Logger
builder.Host.UseSerilog((ctx, config) =>
    config.ReadFrom.Configuration(ctx.Configuration));
#endregion

#region Database Connection
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("ConnString")));
#endregion

#region Add Identity
builder.Services.AddIdentity<User, Role>()
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders();
#endregion

#region Dependencies
Dependencies.InjectDependencies(builder.Services);
#endregion

#region Password Configuration
builder.Services.Configure<IdentityOptions>(options =>
{
    options.Password.RequireDigit = false;
    options.Password.RequireLowercase = false;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = false;
    options.Password.RequiredLength = 6;
    options.Password.RequiredUniqueChars = 1;
});
#endregion

#region Authorization Policies
builder.Services.AddPermissionPolicies();
#endregion

#region Email Settings
builder.Services.Configure<EmailSettings>(
    builder.Configuration.GetSection("EmailSettings"));
#endregion

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.AccessDeniedPath = "/Error/AccessDenied";
    options.ExpireTimeSpan = TimeSpan.FromMinutes(60);
});

builder.Services.AddControllersWithViews();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Dashboard/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
//else
//{
//    app.UseDeveloperExceptionPage(); // only in dev
//}

app.UseMiddleware<ExceptionHandlerMiddleware>();

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Dashboard}/{action=Index}/{id?}");

using (var scope = app.Services.CreateScope())
{
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<Role>>();
    await RolePermissionsSeeder.SeedAsync(roleManager);
}

app.Run();
