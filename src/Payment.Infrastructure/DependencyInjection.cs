using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Payment.Application.Interfaces;
using Payment.Application.Models;
using Payment.Domain.Interfaces;
using Payment.Infrastructure.Connectors;
using Payment.Infrastructure.Connectors.Nestpay;
using Payment.Infrastructure.Events;
using Payment.Infrastructure.Services.Ledger;
using Payment.Infrastructure.Logging;
using Payment.Infrastructure.Persistence;
using Payment.Infrastructure.Services;
using Payment.Infrastructure.Resilience;
using Payment.Infrastructure.Services.Monitoring;
using Polly;
using Polly.Registry;

namespace Payment.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        // Encryption Service (Singleton because it's stateless and used in OnModelCreating)
        services.AddSingleton<IEncryptionService, AesEncryptionService>();

        var defaultConnection = configuration.GetConnectionString("DefaultConnection") ?? "";
        services.AddDbContext<ApplicationDbContext>(options =>
        {
            options.UseNpgsql(defaultConnection)
                   .UseSnakeCaseNamingConvention();
        });

        // DbContext kaydı
        services.AddScoped<IAppDbContext>(sp => sp.GetRequiredService<ApplicationDbContext>());
        
        // Domain Event Dispatcher
        services.AddScoped<IDomainEventDispatcher, DomainEventDispatcher>();

        // Services
        services.AddScoped<IInstallmentService, InstallmentService>();
        services.AddScoped<IBinService, BinService>();
        services.AddScoped<ICardService, CardService>();

        // SOLID Refactoring Services - Centralized business logic
        services.AddScoped<IMerchantContextService, MerchantContextService>();
        services.AddScoped<IConnectorSelectionService, ConnectorSelectionService>();
        services.AddScoped<IBuyerManagementService, BuyerManagementService>();
        services.AddScoped<ITransactionBuilderService, TransactionBuilderService>();

        // Routing
        services.AddScoped<IPaymentRouter, Payment.Infrastructure.Routing.PaymentRouter>();
        services.AddScoped<IRoutingStrategy, Payment.Infrastructure.Routing.Strategies.BinRoutingStrategy>();
        services.AddScoped<IRoutingStrategy, Payment.Infrastructure.Routing.Strategies.PriorityRoutingStrategy>();
        services.AddScoped<IRoutingStrategy, Payment.Infrastructure.Routing.Strategies.CostRoutingStrategy>();
        services.AddScoped<IRoutingStrategy, Payment.Infrastructure.Routing.Strategies.MerchantPreferenceRoutingStrategy>();
        services.AddScoped<IConnectorRouter, ConnectorRouter>();
        services.AddScoped<IPaymentService, PaymentService>();
        services.AddScoped(typeof(IRepository<>), typeof(Repository<>));

        // Monitoring & Resilience
        services.AddScoped<IConnectorMetricsService, ConnectorMetricsService>();

        services.AddSingleton<IPolicyRegistry<string>, PolicyRegistry>(sp =>
        {
            var registry = new PolicyRegistry();
            
            // Create policies without metrics service (which is scoped)
            void AddPolicies(string bankCode)
            {
                // Retry Policy - simple retry without metrics
                var retryPolicy = Policy<HttpResponseMessage>
                    .Handle<HttpRequestException>()
                    .OrResult(msg => !msg.IsSuccessStatusCode)
                    .WaitAndRetryAsync(3, retryAttempt => TimeSpan.FromSeconds(Math.Pow(2, retryAttempt)));
                    
                registry.Add($"{bankCode}-Retry", retryPolicy);
                
                // Circuit Breaker Policy - with basic configuration
                var circuitBreakerPolicy = Policy<HttpResponseMessage>
                    .Handle<HttpRequestException>()
                    .OrResult(msg => !msg.IsSuccessStatusCode)
                    .CircuitBreakerAsync(5, TimeSpan.FromSeconds(30));
                    
                registry.Add($"{bankCode}-CB", circuitBreakerPolicy);
            }

            AddPolicies("Nestpay");
            AddPolicies("Halkbank");
            AddPolicies("IsBank");
            AddPolicies("Anadolubank");
            AddPolicies("Akbank");
            AddPolicies("DenizBank");
            AddPolicies("Vakifbank");
            AddPolicies("FormanceLedger");

            return registry;
        });

        services.AddSingleton<IReadOnlyPolicyRegistry<string>>(sp => sp.GetRequiredService<IPolicyRegistry<string>>());

        // Connectors
        services.AddTransient<SimulatedPaymentConnector>();
        
        services.AddScoped<NestpayTransformer>();
        services.AddHttpClient<NestpayConnector>()
            .AddHttpMessageHandler(sp => new ConnectorMetricsLoggingHandler(sp.GetRequiredService<IConnectorMetricsService>(), "Nestpay"))
            .AddHttpMessageHandler(sp => new DatabaseLoggingHandler(sp, "Nestpay"))
            .AddPolicyHandlerFromRegistry("Nestpay-Retry")
            .AddPolicyHandlerFromRegistry("Nestpay-CB");

        services.AddScoped<Payment.Infrastructure.Connectors.Halkbank.HalkbankTransformer>();
        services.AddHttpClient<Payment.Infrastructure.Connectors.Halkbank.HalkbankConnector>()
            .AddHttpMessageHandler(sp => new ConnectorMetricsLoggingHandler(sp.GetRequiredService<IConnectorMetricsService>(), "Halkbank"))
            .AddHttpMessageHandler(sp => new DatabaseLoggingHandler(sp, "Halkbank"))
            .AddPolicyHandlerFromRegistry("Halkbank-Retry")
            .AddPolicyHandlerFromRegistry("Halkbank-CB");

        services.AddScoped<Payment.Infrastructure.Connectors.IsBank.IsBankTransformer>();
        services.AddHttpClient<Payment.Infrastructure.Connectors.IsBank.IsBankConnector>()
            .AddHttpMessageHandler(sp => new ConnectorMetricsLoggingHandler(sp.GetRequiredService<IConnectorMetricsService>(), "IsBank"))
            .AddHttpMessageHandler(sp => new DatabaseLoggingHandler(sp, "IsBank"))
            .AddPolicyHandlerFromRegistry("IsBank-Retry")
            .AddPolicyHandlerFromRegistry("IsBank-CB");

        services.AddScoped<Payment.Infrastructure.Connectors.Anadolubank.AnadolubankTransformer>();
        services.AddHttpClient<Payment.Infrastructure.Connectors.Anadolubank.AnadolubankConnector>()
            .AddHttpMessageHandler(sp => new ConnectorMetricsLoggingHandler(sp.GetRequiredService<IConnectorMetricsService>(), "Anadolubank"))
            .AddHttpMessageHandler(sp => new DatabaseLoggingHandler(sp, "Anadolubank"))
            .AddPolicyHandlerFromRegistry("Anadolubank-Retry")
            .AddPolicyHandlerFromRegistry("Anadolubank-CB");

        services.AddScoped<Payment.Infrastructure.Connectors.Akbank.AkbankTransformer>();
        services.AddHttpClient<Payment.Infrastructure.Connectors.Akbank.AkbankConnector>()
            .AddHttpMessageHandler(sp => new ConnectorMetricsLoggingHandler(sp.GetRequiredService<IConnectorMetricsService>(), "Akbank"))
            .AddHttpMessageHandler(sp => new DatabaseLoggingHandler(sp, "Akbank"))
            .AddPolicyHandlerFromRegistry("Akbank-Retry")
            .AddPolicyHandlerFromRegistry("Akbank-CB");

        services.AddScoped<Payment.Infrastructure.Connectors.DenizBank.DenizBankTransformer>();
        services.AddHttpClient<Payment.Infrastructure.Connectors.DenizBank.DenizBankConnector>()
            .AddHttpMessageHandler(sp => new ConnectorMetricsLoggingHandler(sp.GetRequiredService<IConnectorMetricsService>(), "DenizBank"))
            .AddHttpMessageHandler(sp => new DatabaseLoggingHandler(sp, "DenizBank"))
            .AddPolicyHandlerFromRegistry("DenizBank-Retry")
            .AddPolicyHandlerFromRegistry("DenizBank-CB");

        services.AddScoped<Payment.Infrastructure.Connectors.Vakifbank.VakifbankTransformer>();
        services.AddHttpClient<Payment.Infrastructure.Connectors.Vakifbank.VakifbankConnector>()
            .AddHttpMessageHandler(sp => new ConnectorMetricsLoggingHandler(sp.GetRequiredService<IConnectorMetricsService>(), "Vakifbank"))
            .AddHttpMessageHandler(sp => new DatabaseLoggingHandler(sp, "Vakifbank"))
            .AddPolicyHandlerFromRegistry("Vakifbank-Retry")
            .AddPolicyHandlerFromRegistry("Vakifbank-CB");

        // Metrics & Performance
        services.AddSingleton<StackExchange.Redis.IConnectionMultiplexer>(sp => 
            StackExchange.Redis.ConnectionMultiplexer.Connect(configuration.GetConnectionString("Redis") ?? "localhost"));
        services.AddScoped<Payment.Domain.Interfaces.IMetricsCollector, Payment.Infrastructure.Services.Metrics.RedisMetricsCollector>();

        // Logging Configuration Options
        services.Configure<LoggingOptions>(configuration.GetSection(LoggingOptions.SectionName));
        services.Configure<ServiceOptions>(configuration.GetSection(ServiceOptions.SectionName));

        // Background Jobs
        services.AddHostedService<Payment.Infrastructure.BackgroundJobs.BinSyncWorker>();

        // Svix & Webhook
        services.Configure<Payment.Infrastructure.Services.AppSvixOptions>(configuration.GetSection(Payment.Infrastructure.Services.AppSvixOptions.SectionName));
        services.AddScoped<IWebhookService, Payment.Infrastructure.Services.SvixWebhookService>();

        // Ledger Integration
        services.Configure<LedgerOptions>(configuration.GetSection(LedgerOptions.SectionName));
        services.AddScoped<ILedgerService, LedgerService>();
        services.AddHttpClient<ILedgerClient, FormanceLedgerClient>()
            .AddHttpMessageHandler(sp => new ConnectorMetricsLoggingHandler(sp.GetRequiredService<IConnectorMetricsService>(), "FormanceLedger"))
            .AddPolicyHandlerFromRegistry("FormanceLedger-Retry")
            .AddPolicyHandlerFromRegistry("FormanceLedger-CB");

        // Reconciliation
        services.Configure<Payment.Infrastructure.Services.Reconciliation.ReconciliationOptions>(
            configuration.GetSection(Payment.Infrastructure.Services.Reconciliation.ReconciliationOptions.SectionName));
        services.AddScoped<IReconciliationService, Payment.Infrastructure.Services.Reconciliation.ReconciliationService>();


        // Marketplace
        services.AddScoped<ISplitCalculator, Payment.Domain.Services.SplitCalculator>();

        // Multi-Currency
        services.AddScoped<IExchangeRateService, ExchangeRateService>();
        services.AddScoped<IDccService, DccService>();

        // Privacy & GDPR
        services.AddScoped<IAnonymizationService, AnonymizationService>();
        services.AddScoped<IUserDataExportService, UserDataExportService>();

        // Rate Limiting
        services.AddScoped<IRateLimitService, RateLimitService>();
        services.AddMemoryCache(); // For in-memory fallback


        // SLA Monitoring
        services.Configure<Payment.Infrastructure.Services.Monitoring.SlaOptions>(
            configuration.GetSection(Payment.Infrastructure.Services.Monitoring.SlaOptions.SectionName));
        services.AddScoped<ISlaService, Payment.Infrastructure.Services.Monitoring.SlaService>();

        // File Storage
        services.AddScoped<IFileStorageService, LocalFileStorageService>();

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