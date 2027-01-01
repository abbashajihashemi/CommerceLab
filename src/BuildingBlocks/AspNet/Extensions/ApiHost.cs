using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Hosting;
using Serilog;

namespace BuildingBlocks.AspNet.Extensions;

public static class ApiHost
{
    public static async Task<int> RunAsync(
        string[] args,
        string applicationName,
        Action<WebApplicationBuilder>? configureBuilder = null,
        Action<WebApplication>? configureApp = null)
    {
        Log.Logger = new LoggerConfiguration()
            .Enrich.FromLogContext()
            .WriteTo.Console()
            .CreateBootstrapLogger();

        try
        {
            Log.Information("Starting {0}", applicationName);

            var app = Build(args, applicationName, configureBuilder, configureApp);
            await app.RunAsync();

            Log.Information("{0} stopped cleanly", applicationName);
            return 0;
        }
        catch (Exception e) when (e is not HostAbortedException)
        {
            Log.Fatal(e, "{0} terminated unexpectedly", applicationName);
            return 1;
        }
        finally
        {
            await Log.CloseAndFlushAsync();
        }
    }

    private static WebApplication Build(
        string[] args,
        string applicationName,
        Action<WebApplicationBuilder>? configureBuilder,
        Action<WebApplication>? configureApp)
    {
        var builder = WebApplication.CreateBuilder(args);

        builder.Host.UseDefaultServiceProvider(options =>
        {
            options.ValidateScopes = true;
            options.ValidateOnBuild = true;
        });

        builder.WebHost.ConfigureKestrel(options => options.AddServerHeader = false);
        builder.Host.UseSerilogLogging(applicationName);
        builder.Services.AddDefaultApiServices();
        configureBuilder?.Invoke(builder);

        var app = builder.Build();
        app.UseApiPipeline();
        configureApp?.Invoke(app);

        return app;
    }
}
