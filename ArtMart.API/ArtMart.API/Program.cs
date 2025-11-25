using ArtMart.API.Constants;
using ArtMart.API.Extensions;
using ArtMart.API.Middleware;
using ArtMart.Application;
using ArtMart.Infrastructure;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using Serilog;

try
{
    var builder = WebApplication.CreateBuilder(args);

    // Configure Serilog early for startup logging
    ConfigureSerilog(builder);

    Log.Information("Starting ArtMart API application");

    // Configure services
    ConfigureServices(builder.Services, builder.Configuration);

    var app = builder.Build();

    // Configure middleware pipeline
    ConfigureMiddleware(app);

    Log.Information("ArtMart API application configured successfully");
    
    await app.RunAsync();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Application terminated unexpectedly");
    throw new InvalidOperationException("ArtMart API failed to start. Check logs for details.", ex);
}
finally
{
    try
    {
        await Log.CloseAndFlushAsync();
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Failed to close and flush logs: {ex.Message}");
    }
}

static void ConfigureSerilog(WebApplicationBuilder builder)
{
    builder.Logging.ClearProviders();

    Log.Logger = new LoggerConfiguration()
        .MinimumLevel.Information()
        .MinimumLevel.Override("Microsoft", Serilog.Events.LogEventLevel.Warning)
        .MinimumLevel.Override("Microsoft.Hosting.Lifetime", Serilog.Events.LogEventLevel.Information)
        .WriteTo.Console()
        .WriteTo.File(
            path: AppConstants.Logging.LogPath,
            rollingInterval: RollingInterval.Day,
            retainedFileCountLimit: 7,
            outputTemplate: AppConstants.Logging.OutputTemplate
        )
        .CreateLogger();

    builder.Host.UseSerilog();
}

static void ConfigureServices(IServiceCollection services, IConfiguration configuration)
{
    // Layer Dependencies
    services.AddInfrastructure(configuration);
    services.AddApplication();

    // Controllers with optimized JSON settings
    services.AddControllers(options =>
    {
        options.SuppressAsyncSuffixInActionNames = false;
    })
    .AddNewtonsoftJson(options =>
    {
        options.SerializerSettings.ReferenceLoopHandling = ReferenceLoopHandling.Ignore;
        options.SerializerSettings.NullValueHandling = NullValueHandling.Ignore;
        options.SerializerSettings.DateFormatHandling = DateFormatHandling.IsoDateFormat;
        options.SerializerSettings.DateTimeZoneHandling = DateTimeZoneHandling.Local;
        options.SerializerSettings.Converters.Add(new StringEnumConverter());
        options.SerializerSettings.DefaultValueHandling = DefaultValueHandling.Ignore;
        options.SerializerSettings.Culture = new System.Globalization.CultureInfo("en-IN");
    });

    // Authentication & Authorization
    services.AddJwtAuthentication(configuration);

    // API Documentation
    services.AddSwaggerWithJwt();

    // CORS Policy
    services.AddCorsPolicy();

    // Health Checks
    services.AddHealthChecks();

    // Localization for Indian standards
    services.Configure<RequestLocalizationOptions>(options =>
    {
        var supportedCultures = new[] { "en-IN", "hi-IN" };
        options.SetDefaultCulture("en-IN")
               .AddSupportedCultures(supportedCultures)
               .AddSupportedUICultures(supportedCultures);
    });

    // Response Compression
    services.AddResponseCompression(options =>
    {
        options.EnableForHttps = true;
    });

}

static void ConfigureMiddleware(WebApplication app)
{
    // Exception handling (must be first)
    app.UseMiddleware<ExceptionMiddleware>();

    // Development-specific middleware
    if (app.Environment.IsDevelopment())
    {
        app.UseSwagger();
        app.UseSwaggerUI(c =>
        {
            c.SwaggerEndpoint("/swagger/v1/swagger.json", "ArtMart API V1");
        });
    }

    // Health check endpoint
    app.MapHealthChecks("/health");

    // Root endpoint
    app.MapGet("/", () =>
    {
        Log.Information(ApiConstants.Messages.ApiRunning);
        return Results.Ok(new { 
            Message = ApiConstants.Messages.WelcomeMessage,
            Version = "1.0.0",
            Environment = app.Environment.EnvironmentName,
            Timestamp = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, TimeZoneInfo.FindSystemTimeZoneById("India Standard Time"))
        });
    }).WithName("Root").WithTags("Health");

    // Security and performance middleware
    app.UseResponseCompression();
    app.UseHttpsRedirection();
    app.UseRequestLocalization();
    app.UseCors(AppConstants.Policies.AllowReact);
    
    // Authentication & Authorization
    app.UseAuthentication();
    app.UseAuthorization();
    
    // Static files
    app.UseStaticFiles();

    // API Controllers
    app.MapControllers();
    
    // SignalR Hub
    app.MapHub<ArtMart.Application.Hubs.AuctionHub>(AppConstants.Hub.AuctionHubPath);
}
