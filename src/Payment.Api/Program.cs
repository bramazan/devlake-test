using Asp.Versioning;
using MassTransit;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Payment.Api.Infrastructure;
using Payment.Api.Infrastructure.Middleware;
using Payment.Application.Options;
using StackExchange.Redis;
using Payment.Application.Features.Installments.Queries;
using Payment.Infrastructure;
using Payment.Infrastructure.Logging;

using Serilog;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Payment.Api.Infrastructure.HealthChecks;

// Create bootstrap logger for startup logging
Log.Logger = LoggingConfiguration.CreateBootstrapLogger();

try
{
    Log.Information("Starting Payment API...");

    // Register CodePagesEncodingProvider for ISO-8859-9 support
    System.Text.Encoding.RegisterProvider(System.Text.CodePagesEncodingProvider.Instance);

    var builder = WebApplication.CreateBuilder(args);

    // Configure Serilog with structured logging
    builder.Host.UseSerilog((context, services, configuration) =>
    {
        var serviceName = context.Configuration.GetValue<string>("Service:Name") ?? "payment-api";
        var serviceVersion = context.Configuration.GetValue<string>("Service:Version");
        var nodeName = context.Configuration.GetValue<string>("Service:Node") ?? Environment.MachineName;

        var formatter = new StructuredLogFormatter(
            serviceName,
            serviceVersion,
            context.HostingEnvironment.EnvironmentName,
            nodeName);

        configuration
            .MinimumLevel.Information()
            .MinimumLevel.Override("Microsoft", Serilog.Events.LogEventLevel.Warning)
            .MinimumLevel.Override("Microsoft.EntityFrameworkCore", Serilog.Events.LogEventLevel.Warning)
            .MinimumLevel.Override("System", Serilog.Events.LogEventLevel.Warning)
            .Enrich.FromLogContext()
            .Enrich.WithMachineName()
            .Enrich.WithThreadId()
            .Enrich.WithEnvironmentName()
            .Enrich.With<SensitiveDataMaskingEnricher>()
            .WriteTo.Async(a => a.Console(formatter))
            .ReadFrom.Configuration(context.Configuration);
    });

    // Add services to the container.
    builder.Services.AddInfrastructure(builder.Configuration);
    builder.Services.AddLoggingServices(builder.Configuration);

    var rabbitUser = builder.Configuration["RabbitMQ:UserName"] ?? "guest";
    var rabbitPass = builder.Configuration["RabbitMQ:Password"] ?? "guest";
    var rabbitHost = builder.Configuration["RabbitMQ:HostName"] ?? "localhost";
    var rabbitPort = builder.Configuration["RabbitMQ:Port"] ?? "5672";
    var rabbitConnectionString = $"amqp://{rabbitUser}:{rabbitPass}@{rabbitHost}:{rabbitPort}";
    
    builder.Services.AddHealthChecks()
        .AddNpgSql(
            connectionString: builder.Configuration.GetConnectionString("DefaultConnection")!,
            name: "postgresql",
            tags: new[] { "ready", "db" })
        .AddRedis(
            redisConnectionString: builder.Configuration.GetConnectionString("Redis")!,
            name: "redis",
            tags: new[] { "ready", "redis" })
        .AddRabbitMQ(
            sp => 
            {
                var factory = new RabbitMQ.Client.ConnectionFactory();
                if (Uri.TryCreate(rabbitConnectionString, UriKind.Absolute, out var uri))
                {
                    factory.Uri = uri;
                    factory.RequestedConnectionTimeout = TimeSpan.FromSeconds(2);
                }
                else
                {
                    factory.HostName = rabbitHost;
                    if (int.TryParse(rabbitPort, out var port)) factory.Port = port;
                    factory.UserName = rabbitUser;
                    factory.Password = rabbitPass;
                }
                return factory.CreateConnectionAsync().GetAwaiter().GetResult();
            },
            name: "rabbitmq",
            tags: new[] { "ready", "messaging" })
        .AddCheck<ConnectorHealthCheck>("connectors", tags: new[] { "ready", "connectors" });

    builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
    builder.Services.AddProblemDetails();

    // Configure API Versioning
    builder.Services.AddApiVersioning(options =>
    {
        // Default version: 1.0
        options.DefaultApiVersion = new ApiVersion(1, 0);

        // Use default version when not specified
        options.AssumeDefaultVersionWhenUnspecified = true;

        // Report version information in response headers
        options.ReportApiVersions = true;

        // Read version from URL segment: /v1/payments
        options.ApiVersionReader = new UrlSegmentApiVersionReader();
    })
    .AddMvc()
    .AddApiExplorer(options =>
    {
        // OpenAPI grouping format: 'v1', 'v2'
        options.GroupNameFormat = "'v'VVV";

        // Replace {version} placeholder in routes
        options.SubstituteApiVersionInUrl = true;
    });

    // Redis for Idempotency
    builder.Services.AddSingleton<IConnectionMultiplexer>(sp =>
    {
        var configuration = sp.GetRequiredService<IConfiguration>();
        return ConnectionMultiplexer.Connect(configuration.GetConnectionString("Redis")!);
    });

    builder.Services.AddStackExchangeRedisCache(options =>
    {
        options.Configuration = builder.Configuration.GetConnectionString("Redis");
    });

    builder.Services.AddMemoryCache();

    // Rate Limiting Configuration
    builder.Services.Configure<RateLimitOptions>(builder.Configuration.GetSection(RateLimitOptions.SectionName));

    // MassTransit Configuration
    builder.Services.AddMassTransit(x =>
    {
        // Configure Saga State Machine
        x.AddSagaStateMachine<Payment.Infrastructure.Saga.PaymentSaga, Payment.Infrastructure.Saga.PaymentSagaState>()
            .InMemoryRepository();

        x.UsingRabbitMq((context, cfg) =>
        {
            cfg.Host(rabbitHost, ushort.Parse(rabbitPort), "/", h =>
            {
                h.Username(rabbitUser);
                h.Password(rabbitPass);
            });

            cfg.ConfigureEndpoints(context);
        });
    });

    builder.Services.AddControllers();
    builder.Services.AddRazorPages();

    // Swagger/OpenAPI
    builder.Services.AddEndpointsApiExplorer();
    builder.Services.AddSwaggerGen(options =>
    {
        options.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
        {
            Title = "Payment API",
            Version = "v1",
            Description = "Payment Gateway API for processing transactions"
        });
    });

    // CORS for Portal
    builder.Services.AddCors(options =>
    {
        options.AddPolicy("AllowPortal", policy =>
        {
            policy.WithOrigins(
                    "http://localhost:3000",
                    "http://localhost:3001",
                    "http://127.0.0.1:3000",
                    "http://127.0.0.1:3001")
                .AllowAnyHeader()
                .AllowAnyMethod()
                .AllowCredentials();
        });
    });

    builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(GetInstallmentsQuery).Assembly));

    var app = builder.Build();

    // Data Seeding
    using (var scope = app.Services.CreateScope())
    {
        try 
        {
            var services = scope.ServiceProvider;
            var context = services.GetRequiredService<Payment.Infrastructure.Persistence.ApplicationDbContext>();
            await Payment.Infrastructure.Persistence.DbSeeder.SeedAsync(context);
            Log.Information("Database seeding completed successfully.");
        }
        catch (Exception ex)
        {
            Log.Error(ex, "An error occurred while seeding the database.");
        }
    }

    // Use Correlation ID middleware - must be early in the pipeline
    app.UseCorrelationId();

    // CORS - must be VERY EARLY to cover error responses
    app.UseCors("AllowPortal");

    // Rate Limiting middleware - check rate limits before processing requests
    app.UseMiddleware<RateLimitMiddleware>();

    // Deprecation middleware - inject headers for deprecated endpoints
    app.UseMiddleware<DeprecationMiddleware>();

    app.UseExceptionHandler();

    // Idempotency Middleware
    app.UseMiddleware<IdempotencyMiddleware>();

    // Configure the HTTP request pipeline.
    if (app.Environment.IsDevelopment())
    {
        app.UseSwagger();
        app.UseSwaggerUI(options =>
        {
            options.SwaggerEndpoint("/swagger/v1/swagger.json", "Payment API v1");
            options.RoutePrefix = "swagger";
        });
    }

    app.UseHttpsRedirection();
    app.UseStaticFiles(); // Add Static Files for CSS/JS

    app.MapControllers();
    app.MapRazorPages(); // Map Razor Pages

    // Test endpoints
    app.MapGet("/error-test", () =>
    {
        throw new Exception("Test exception");
    });

    // Logging test endpoint
    app.MapGet("/log-test", (ILogger<Program> logger) =>
    {
        logger.LogInformation("Test log message with correlation ID");
        logger.LogWarning("Test warning with {Parameter}", "test-value");
        
        using (logger.BeginScope(new Dictionary<string, object?>
        {
            ["OrderId"] = 12345,
            ["CustomerId"] = "cust-001",
            ["Amount"] = 150.50m
        }))
        {
            logger.LogInformation("Payment processing started");
        }

        return Results.Ok(new { message = "Log test completed", correlationId = CorrelationIdContext.CorrelationId });
    });

    // Sensitive data masking test endpoint
    app.MapGet("/mask-test", (ILogger<Program> logger) =>
    {
        logger.LogInformation("Testing sensitive data masking: CardNumber={CardNumber}, CVV={CVV}, Email={Email}",
            "4111111111111111", "123", "john.doe@example.com");
        
        return Results.Ok(new { message = "Sensitive data masking test completed - check logs" });
    });

    app.MapControllers();



    app.MapHealthChecks("/health/live", new HealthCheckOptions
    {
        Predicate = _ => false
    });
    
    app.MapHealthChecks("/health/ready", new HealthCheckOptions
    {
        Predicate = check => check.Tags.Contains("ready")
    });
    
    app.MapHealthChecks("/health", new HealthCheckOptions
    {
        Predicate = _ => true,
        AllowCachingResponses = false
    });

    Log.Information("Payment API started successfully");

    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Payment API terminated unexpectedly");
}
finally
{
    Log.CloseAndFlush();
}

// Make Program class accessible for integration tests
public partial class Program { }