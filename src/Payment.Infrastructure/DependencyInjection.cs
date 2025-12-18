using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Payment.Application.Interfaces;
using Payment.Domain.Interfaces;
using Payment.Infrastructure.Connectors;
using Payment.Infrastructure.Connectors.Nestpay;
using Payment.Infrastructure.Events;
using Payment.Infrastructure.Services.Ledger;
using Payment.Infrastructure.Logging;
using Payment.Infrastructure.Persistence;
using Payment.Infrastructure.Services;
using Payment.Infrastructure.Resilience;

namespace Payment.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseNpgsql(configuration.GetConnectionString("DefaultConnection"))
                   .UseSnakeCaseNamingConvention());

        // DbContext kaydı
        services.AddScoped<IAppDbContext>(sp => sp.GetRequiredService<ApplicationDbContext>());
        
        // Domain Event Dispatcher
        services.AddScoped<IDomainEventDispatcher, DomainEventDispatcher>();

        // Services
        services.AddScoped<IInstallmentService, InstallmentService>();
        services.AddScoped<IBinService, BinService>();
        
        // Routing
        services.AddScoped<IPaymentRouter, Payment.Infrastructure.Routing.PaymentRouter>();
        services.AddScoped<IRoutingStrategy, Payment.Infrastructure.Routing.Strategies.BinRoutingStrategy>();
        services.AddScoped<IRoutingStrategy, Payment.Infrastructure.Routing.Strategies.PriorityRoutingStrategy>();
        services.AddScoped<IRoutingStrategy, Payment.Infrastructure.Routing.Strategies.CostRoutingStrategy>();
        services.AddScoped<IRoutingStrategy, Payment.Infrastructure.Routing.Strategies.MerchantPreferenceRoutingStrategy>();
        services.AddScoped<IConnectorRouter, ConnectorRouter>();
        services.AddScoped<IPaymentService, PaymentService>();
        services.AddScoped(typeof(IRepository<>), typeof(Repository<>));

        // Connectors
        services.AddTransient<SimulatedPaymentConnector>();
        services.AddScoped<NestpayTransformer>();
        services.AddHttpClient<NestpayConnector>()
            .AddPolicyHandler(ResiliencePolicies.GetRetryPolicy())
            .AddPolicyHandler(ResiliencePolicies.GetCircuitBreakerPolicy());

        services.AddScoped<Payment.Infrastructure.Connectors.Halkbank.HalkbankTransformer>();
        services.AddHttpClient<Payment.Infrastructure.Connectors.Halkbank.HalkbankConnector>()
            .AddPolicyHandler(ResiliencePolicies.GetRetryPolicy())
            .AddPolicyHandler(ResiliencePolicies.GetCircuitBreakerPolicy());

        services.AddScoped<Payment.Infrastructure.Connectors.IsBank.IsBankTransformer>();
        services.AddHttpClient<Payment.Infrastructure.Connectors.IsBank.IsBankConnector>()
            .AddPolicyHandler(ResiliencePolicies.GetRetryPolicy())
            .AddPolicyHandler(ResiliencePolicies.GetCircuitBreakerPolicy());

        services.AddScoped<Payment.Infrastructure.Connectors.Anadolubank.AnadolubankTransformer>();
        services.AddHttpClient<Payment.Infrastructure.Connectors.Anadolubank.AnadolubankConnector>()
            .AddPolicyHandler(ResiliencePolicies.GetRetryPolicy())
            .AddPolicyHandler(ResiliencePolicies.GetCircuitBreakerPolicy());

        services.AddScoped<Payment.Infrastructure.Connectors.Akbank.AkbankTransformer>();
        services.AddHttpClient<Payment.Infrastructure.Connectors.Akbank.AkbankConnector>()
            .AddPolicyHandler(ResiliencePolicies.GetRetryPolicy())
            .AddPolicyHandler(ResiliencePolicies.GetCircuitBreakerPolicy());

        services.AddScoped<Payment.Infrastructure.Connectors.DenizBank.DenizBankTransformer>();
        services.AddHttpClient<Payment.Infrastructure.Connectors.DenizBank.DenizBankConnector>()
            .AddPolicyHandler(ResiliencePolicies.GetRetryPolicy())
            .AddPolicyHandler(ResiliencePolicies.GetCircuitBreakerPolicy());

        services.AddScoped<Payment.Infrastructure.Connectors.Vakifbank.VakifbankTransformer>();
        services.AddHttpClient<Payment.Infrastructure.Connectors.Vakifbank.VakifbankConnector>()
            .AddPolicyHandler(ResiliencePolicies.GetRetryPolicy())
            .AddPolicyHandler(ResiliencePolicies.GetCircuitBreakerPolicy());

        // Metrics & Performance
        services.AddSingleton<StackExchange.Redis.IConnectionMultiplexer>(sp => 
            StackExchange.Redis.ConnectionMultiplexer.Connect(configuration.GetConnectionString("Redis") ?? "localhost"));
        services.AddScoped<Payment.Domain.Interfaces.IMetricsCollector, Payment.Infrastructure.Services.Metrics.RedisMetricsCollector>();

        // Logging Configuration Options
        services.Configure<LoggingOptions>(configuration.GetSection(LoggingOptions.SectionName));
        services.Configure<ServiceOptions>(configuration.GetSection(ServiceOptions.SectionName));

        // Background Jobs
        services.AddHostedService<Payment.Infrastructure.BackgroundJobs.BinSyncWorker>();
        services.AddHostedService<Payment.Infrastructure.BackgroundJobs.WebhookOutboxWorker>();

        // Svix & Webhook
        services.Configure<Payment.Infrastructure.Services.AppSvixOptions>(configuration.GetSection(Payment.Infrastructure.Services.AppSvixOptions.SectionName));
        services.AddScoped<IWebhookService, Payment.Infrastructure.Services.SvixWebhookService>();

        // Ledger Integration
        services.Configure<LedgerOptions>(configuration.GetSection(LedgerOptions.SectionName));
        services.AddScoped<ILedgerService, LedgerService>();
        services.AddHttpClient<ILedgerClient, FormanceLedgerClient>()
            .AddPolicyHandler(ResiliencePolicies.GetRetryPolicy())
            .AddPolicyHandler(ResiliencePolicies.GetCircuitBreakerPolicy());

        // Reconciliation
        services.Configure<Payment.Infrastructure.Services.Reconciliation.ReconciliationOptions>(
            configuration.GetSection(Payment.Infrastructure.Services.Reconciliation.ReconciliationOptions.SectionName));
        services.AddScoped<IReconciliationService, Payment.Infrastructure.Services.Reconciliation.ReconciliationService>();

        return services;
    }

    /// <summary>
    /// Adds logging-related services to the service collection.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <param name="configuration">The configuration.</param>
    /// <returns>The service collection for chaining.</returns>
    public static IServiceCollection AddLoggingServices(this IServiceCollection services, IConfiguration configuration)
    {
        // Register logging options
        services.Configure<LoggingOptions>(configuration.GetSection(LoggingOptions.SectionName));
        services.Configure<ServiceOptions>(configuration.GetSection(ServiceOptions.SectionName));

        return services;
    }
}