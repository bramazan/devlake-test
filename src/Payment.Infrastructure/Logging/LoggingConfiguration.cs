using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Serilog;
using Serilog.Events;

namespace Payment.Infrastructure.Logging;

/// <summary>
/// Provides configuration methods for setting up Serilog logging with ECS-compatible output.
/// </summary>
public static class LoggingConfiguration
{
    /// <summary>
    /// Default service name used if not specified in configuration.
    /// </summary>
    public const string DefaultServiceName = "payment-api";

    /// <summary>
    /// Configuration section name for logging settings.
    /// </summary>
    public const string LoggingConfigSection = "Logging";

    /// <summary>
    /// Configuration section name for service info.
    /// </summary>
    public const string ServiceConfigSection = "Service";

    /// <summary>
    /// Configures Serilog with ECS-compatible structured logging.
    /// </summary>
    /// <param name="hostBuilder">The host builder.</param>
    /// <returns>The host builder for chaining.</returns>
    public static IHostBuilder UseStructuredLogging(this IHostBuilder hostBuilder)
    {
        return hostBuilder.UseSerilog((context, services, configuration) =>
        {
            ConfigureSerilog(configuration, context.Configuration, context.HostingEnvironment);
        });
    }

    /// <summary>
    /// Configures Serilog with ECS-compatible structured logging for minimal API.
    /// </summary>
    /// <param name="builder">The host application builder.</param>
    /// <returns>The host application builder for chaining.</returns>
    public static IHostApplicationBuilder UseStructuredLogging(this IHostApplicationBuilder builder)
    {
        builder.Services.AddSerilog((services, configuration) =>
        {
            ConfigureSerilog(configuration, builder.Configuration, builder.Environment);
        });

        return builder;
    }

    /// <summary>
    /// Configures Serilog with the specified settings.
    /// </summary>
    private static void ConfigureSerilog(
        LoggerConfiguration loggerConfiguration,
        IConfiguration configuration,
        IHostEnvironment environment)
    {
        // Get service configuration
        var serviceName = configuration.GetValue<string>($"{ServiceConfigSection}:Name") ?? DefaultServiceName;
        var serviceVersion = configuration.GetValue<string>($"{ServiceConfigSection}:Version");
        var nodeName = configuration.GetValue<string>($"{ServiceConfigSection}:Node") ?? Environment.MachineName;

        // Create structured log formatter
        var formatter = new StructuredLogFormatter(
            serviceName,
            serviceVersion,
            environment.EnvironmentName,
            nodeName);

        // Base configuration
        loggerConfiguration
            .MinimumLevel.Information()
            .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
            .MinimumLevel.Override("Microsoft.EntityFrameworkCore", LogEventLevel.Warning)
            .MinimumLevel.Override("System", LogEventLevel.Warning)
            .Enrich.FromLogContext()
            .Enrich.WithMachineName()
            .Enrich.WithThreadId()
            .Enrich.WithEnvironmentName()
            .Enrich.With<SensitiveDataMaskingEnricher>();

        // Environment-specific configuration
        if (environment.IsDevelopment())
        {
            loggerConfiguration.MinimumLevel.Debug();
        }

        // Console output with structured formatter (async)
        loggerConfiguration.WriteTo.Async(a =>
            a.Console(formatter), bufferSize: 500);

        // Read additional configuration from appsettings
        loggerConfiguration.ReadFrom.Configuration(configuration);
    }

    /// <summary>
    /// Creates a bootstrap logger for application startup.
    /// This logger is used before the full configuration is available.
    /// </summary>
    /// <returns>A bootstrap logger.</returns>
    public static ILogger CreateBootstrapLogger()
    {
        return new LoggerConfiguration()
            .MinimumLevel.Information()
            .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
            .Enrich.FromLogContext()
            .WriteTo.Console(new StructuredLogFormatter())
            .CreateBootstrapLogger();
    }

    /// <summary>
    /// Creates a logger for application startup with basic configuration.
    /// </summary>
    /// <param name="serviceName">The service name.</param>
    /// <param name="environment">The environment name.</param>
    /// <returns>A configured logger.</returns>
    public static ILogger CreateStartupLogger(string? serviceName = null, string? environment = null)
    {
        var formatter = new StructuredLogFormatter(
            serviceName ?? DefaultServiceName,
            null,
            environment ?? "Unknown",
            Environment.MachineName);

        return new LoggerConfiguration()
            .MinimumLevel.Debug()
            .Enrich.FromLogContext()
            .Enrich.WithMachineName()
            .Enrich.With<SensitiveDataMaskingEnricher>()
            .WriteTo.Console(formatter)
            .CreateLogger();
    }

    /// <summary>
    /// Closes and flushes the Serilog logger.
    /// Should be called during application shutdown.
    /// </summary>
    public static void CloseAndFlush()
    {
        Log.CloseAndFlush();
    }
}

/// <summary>
/// Logging configuration options.
/// </summary>
public sealed class LoggingOptions
{
    /// <summary>
    /// Configuration section name.
    /// </summary>
    public const string SectionName = "Logging";

    /// <summary>
    /// Gets or sets whether to include request/response logging.
    /// </summary>
    public bool EnableRequestLogging { get; set; } = true;

    /// <summary>
    /// Gets or sets whether to enable async logging.
    /// </summary>
    public bool EnableAsync { get; set; } = true;

    /// <summary>
    /// Gets or sets the async buffer size.
    /// </summary>
    public int AsyncBufferSize { get; set; } = 500;

    /// <summary>
    /// Gets or sets the correlation ID header name.
    /// </summary>
    public string CorrelationIdHeaderName { get; set; } = "X-Correlation-Id";

    /// <summary>
    /// Gets or sets whether to include correlation ID in response headers.
    /// </summary>
    public bool IncludeCorrelationIdInResponse { get; set; } = true;
}

/// <summary>
/// Service configuration options.
/// </summary>
public sealed class ServiceOptions
{
    /// <summary>
    /// Configuration section name.
    /// </summary>
    public const string SectionName = "Service";

    /// <summary>
    /// Gets or sets the service name.
    /// </summary>
    public string Name { get; set; } = LoggingConfiguration.DefaultServiceName;

    /// <summary>
    /// Gets or sets the service version.
    /// </summary>
    public string? Version { get; set; }

    /// <summary>
    /// Gets or sets the environment name.
    /// </summary>
    public string? Environment { get; set; }

    /// <summary>
    /// Gets or sets the node name.
    /// </summary>
    public string? Node { get; set; }
}