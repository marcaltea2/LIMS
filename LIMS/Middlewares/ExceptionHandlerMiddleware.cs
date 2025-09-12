using Applications.DTOs;
using Applications.Interfaces;
using Data_Access.DbContext;
using System.Net;

namespace LIMS.Middlewares
{
    public class ExceptionHandlerMiddleware
    {
        private readonly ILogger<ExceptionHandlerMiddleware> _logger;
        private readonly RequestDelegate _next;
        private readonly IServiceScopeFactory _scopeFactory;

        public ExceptionHandlerMiddleware(ILogger<ExceptionHandlerMiddleware> logger, RequestDelegate next, IServiceScopeFactory scopeFactory)
        {
            _logger = logger;
            _next = next;
            _scopeFactory = scopeFactory;
        }

        public async Task InvokeAsync(HttpContext httpContext)
        {
            try
            {
                await _next(httpContext);
            }
            catch (Exception ex)
            {
                // Extract controller and action from route
                var errorId = Guid.NewGuid().ToString();
                var errorMessage = Uri.EscapeDataString(ex.Message);
                var routeData = httpContext.GetRouteData();
                var controller = routeData?.Values["controller"]?.ToString() ?? "UnknownController";
                var action = routeData?.Values["action"]?.ToString() ?? "UnknownAction";

                //Log Exception
                _logger.LogError(ex, ex.Message);

                httpContext.Response.Redirect($"/Error?errorId={errorId}&message={errorMessage}");

                try
                {
                    //Save error log
                    using (var scope = _scopeFactory.CreateScope())
                    {
                        var auditLogService = scope.ServiceProvider.GetRequiredService<IAuditLogService>();

                        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

                        // Check DB connectivity (will fail fast if DB is unreachable)
                        if (!await context.Database.CanConnectAsync())
                        {
                            _logger.LogWarning("Skipping audit log. Database is unreachable.");
                            return;
                        }

                        await auditLogService.SaveLog(new LogDto
                        {
                            Action = $"{controller}/{action}",
                            ErrorMessage = ex.ToString(),
                            StackTrace = ex.StackTrace,
                            Remarks = $"Exception occurred in {controller}/{action}: {ex.Message}"
                        });
                    }
                }
                catch (Exception logEx)
                {
                    _logger.LogError("Failed to save log to DB.");
                }                
            }
        }
    }
}
