using MassTransit;
using Payment.Infrastructure;
using Payment.Infrastructure.Persistence;
using Payment.Infrastructure.Saga;
using Payment.Infrastructure.Services.Reconciliation;
using Payment.Infrastructure.Services.Settlement;
using Payment.Workflow.Consumers.Ledger;
using Payment.Workflow.Consumers.Fault;
using Payment.Workflow.Workers;

var builder = Host.CreateApplicationBuilder(args);

// Infrastructure Services (DB, Repositories, etc.)
builder.Services.AddInfrastructure(builder.Configuration);

// Reconciliation Options (needed for worker)
builder.Services.Configure<ReconciliationOptions>(
    builder.Configuration.GetSection(ReconciliationOptions.SectionName));

// Settlement Options (needed for worker)
builder.Services.Configure<SettlementOptions>(
    builder.Configuration.GetSection(SettlementOptions.SectionName));

// Background Workers
builder.Services.AddHostedService<ReconciliationWorker>();
builder.Services.AddHostedService<SettlementWorker>();
builder.Services.AddHostedService<SlaMonitorWorker>();

// MassTransit
builder.Services.AddMassTransit(x =>
{
    x.AddDelayedMessageScheduler();

    x.AddConsumer<PaymentCompletedLedgerConsumer>();
    x.AddConsumer<PaymentRefundedLedgerConsumer>();

    // Fault Consumers
    x.AddConsumer<GenericFaultConsumer<Payment.Domain.Events.PaymentCompletedEvent>>();
    x.AddConsumer<GenericFaultConsumer<Payment.Domain.Events.PaymentRefundedEvent>>();

    x.AddSagaStateMachine<PaymentSaga, PaymentSagaState>()
     .EntityFrameworkRepository(r =>
     {
         r.ExistingDbContext<ApplicationDbContext>();
         r.UsePostgres();
     });

    x.UsingRabbitMq((context, cfg) =>
    {
        var rabbitMqConfig = builder.Configuration.GetSection("RabbitMQ");
        cfg.Host(rabbitMqConfig["HostName"], h =>
        {
            h.Username(rabbitMqConfig["UserName"] ?? "guest");
            h.Password(rabbitMqConfig["Password"] ?? "guest");
        });
        
        cfg.UseDelayedMessageScheduler();

        // Retry Policy for all consumers
        cfg.UseMessageRetry(r => r.Exponential(5, TimeSpan.FromSeconds(1), TimeSpan.FromSeconds(30), TimeSpan.FromSeconds(5)));

        cfg.ConfigureEndpoints(context);
    });
});

var host = builder.Build();
host.Run();

