using Applications.Interfaces;
using Common.Helpers.Models;
using Data_Access.DbContext;
using Data_Access.Seeder;
using Domain.Entities;
using LIMS.Extensions;
using LIMS.Middlewares;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;
using Microsoft.Identity.Web;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
#region Azure AD + Identity

builder.Services.AddAuthentication(OpenIdConnectDefaults.AuthenticationScheme)
    .AddMicrosoftIdentityWebApp(builder.Configuration, "AzureAd")
    .EnableTokenAcquisitionToCallDownstreamApi(new[] { "user.read" })
    .AddInMemoryTokenCaches();

// Configure OpenIdConnect events
builder.Services.Configure<OpenIdConnectOptions>(
    OpenIdConnectDefaults.AuthenticationScheme,
    options =>
    {
        options.SignedOutRedirectUri = "/Account/Login";

        options.Scope.Clear();
        options.Scope.Add("openid");
        options.Scope.Add("profile");
        options.Scope.Add("email");
        options.Scope.Add("user.read");
        options.Scope.Add("offline_access");

        options.SaveTokens = true;
        options.ResponseType = "code";

        options.Events.OnTokenValidated = async context =>
        {
            var pathBase = context.HttpContext.Request.PathBase.HasValue
                ? context.HttpContext.Request.PathBase.Value
                : "";

            // Build the full redirect URL
            var loginUrl = pathBase + "/Account/Login?error=NotRegistered";
            var loginErrorUrl = pathBase + "/Account/Login?error=TokenStorageFailed";
            try
            {
                var accessToken = context.TokenEndpointResponse?.AccessToken
                       ?? context.Properties?.GetTokenValue("access_token");

                if (string.IsNullOrEmpty(accessToken))
                {
                    Console.WriteLine("No access_token found!");
                }

                var azureLoginService = context.HttpContext.RequestServices
                    .GetRequiredService<IAuthService>();

                var success = await azureLoginService.SignInAzureUser(
                    context.Principal!,
                    context.HttpContext,
                    accessToken
                );

                if (!success)
                {
                    //context.Response.Redirect("/Account/Login?error=NotRegistered");
                    context.Response.Redirect(loginUrl);
                    context.HandleResponse();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ERROR in OnTokenValidated: {ex.Message}");
                Console.WriteLine($"Stack trace: {ex.StackTrace}");
                // Don't fail authentication, just log the error
                // Or redirect with error
                //context.Response.Redirect("/Account/Login?error=TokenStorageFailed");
                context.Response.Redirect(loginErrorUrl);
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
    options.UseSqlServer(builder.Configuration.GetConnectionString("ConnString"),
    o => o.UseCompatibilityLevel(120) // This is to ensure compatibility with SQL Server 2014, which is the minimum supported version for EF Core 8.0
    ));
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

var pathBase = builder.Configuration["PathBase"] ?? "/lims";
if (!app.Environment.IsDevelopment())
{
    app.UsePathBase(pathBase);
}

var fileServer = builder.Configuration["FileStorage:FileServer"] ?? @"\\petron.local\public\BSG\Attachments\LIMS";
var urlPrefix = builder.Configuration["FileStorage:UrlPrefix"] ?? "/lims-files";
app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(fileServer),
    RequestPath = urlPrefix
});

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
