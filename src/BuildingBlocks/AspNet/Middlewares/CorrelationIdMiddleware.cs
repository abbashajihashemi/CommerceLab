using BuildingBlocks.AspNet.Logging;
using Microsoft.AspNetCore.Http;

namespace BuildingBlocks.AspNet.Middlewares;

public class CorrelationIdMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(HttpContext context)
    {
        var correlationId = context.Request.Headers[LogProperties.CorrelationIdHeader].FirstOrDefault()
                            ?? Guid.NewGuid().ToString("N");

        context.Items[LogProperties.CorrelationId] = correlationId;
        context.Response.Headers[LogProperties.CorrelationIdHeader] = correlationId;

        using (Serilog.Context.LogContext.PushProperty(LogProperties.CorrelationId, correlationId))
        {
            await next(context);
        }
    }
}
