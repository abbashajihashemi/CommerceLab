using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.Extensions.DependencyInjection;
using BuildingBlocks.AspNet.Middlewares;
using Serilog;

namespace BuildingBlocks.AspNet.Extensions;

public static class WebApplicationExtensions
{
    public static void UseApiPipeline(this WebApplication app)
    {
        app.UseRequestLogging();

        // Only wire ExceptionHandlerMiddleware when the service registered
        // IExceptionHandler implementations; otherwise the host default applies.
        if (app.Services.GetServices<IExceptionHandler>().Any())
            app.UseExceptionHandler();

        app.MapControllers();
        app.MapHealthChecks("/health");
    }

    public static void UseRequestLogging(this WebApplication app)
    {
        app.UseMiddleware<CorrelationIdMiddleware>();

        app.UseSerilogRequestLogging(options =>
        {
            options.GetLevel = (httpContext, _, ex) =>
            {
                if (httpContext.Request.Path.StartsWithSegments("/health"))
                    return Serilog.Events.LogEventLevel.Verbose;

                return ex != null || httpContext.Response.StatusCode >= 500
                    ? Serilog.Events.LogEventLevel.Error
                    : Serilog.Events.LogEventLevel.Information;
            };

            options.EnrichDiagnosticContext = (diagnosticContext, httpContext) =>
            {
                diagnosticContext.Set("RequestHost", httpContext.Request.Host.Value);
                diagnosticContext.Set("RequestScheme", httpContext.Request.Scheme);
                diagnosticContext.Set("UserAgent", httpContext.Request.Headers.UserAgent.ToString());
                diagnosticContext.Set("ClientIP", httpContext.Connection.RemoteIpAddress?.ToString());
            };
        });
    }
}
