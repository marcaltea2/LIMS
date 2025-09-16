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
                var errorId = Guid.NewGuid();
                var errorMessage = Uri.EscapeDataString(ex.Message);
                var routeData = httpContext.GetRouteData();
                var controller = routeData?.Values["controller"]?.ToString() ?? "";
                var action = routeData?.Values["action"]?.ToString() ?? "";

                // Always log to file/console first
                _logger.LogError(ex, "Unhandled exception in {Controller}/{Action}. ErrorId: {ErrorId}", controller, action, errorId);

                // Try saving to DB safely
                await TrySaveLogAsync(errorId, controller, action, ex);

                // Redirect user to error page
                if (!httpContext.Response.HasStarted)
                {
                    httpContext.Response.Clear();
                    httpContext.Response.Redirect($"/Error?errorId={errorId}&message={errorMessage}");
                    return; // ✅ Stop pipeline
                }
            }
        }

        private async Task TrySaveLogAsync(Guid errorId, string controller, string action, Exception ex)
        {
            try
            {
                using var scope = _scopeFactory.CreateScope();
                var activityLoggerService = scope.ServiceProvider.GetRequiredService<IActivityLoggerService>();
                var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

                // Check DB connectivity
                if (!await context.Database.CanConnectAsync())
                {
                    _logger.LogWarning("Skipping audit log. Database is unreachable. ErrorId: {ErrorId}", errorId);
                    return;
                }

                await activityLoggerService.LogErrorAsync(errorId, $"{controller}/{action}", ex);

                _logger.LogInformation("Error {ErrorId} successfully logged to DB.", errorId);
            }
            catch (Exception logEx)
            {
                // Fallback logging only
                _logger.LogError(logEx, "Failed to save log to DB. ErrorId: {ErrorId}", errorId);
            }
        }
    }
}
