using MassTransit;
using Payment.Infrastructure;
using Payment.Infrastructure.Persistence;
using Payment.Infrastructure.Saga;
using Payment.Workflow.Consumers.Ledger;

var builder = Host.CreateApplicationBuilder(args);

// Infrastructure Services (DB, Repositories, etc.)
builder.Services.AddInfrastructure(builder.Configuration);

// MassTransit
builder.Services.AddMassTransit(x =>
{
    x.AddDelayedMessageScheduler();

    x.AddConsumer<PaymentCompletedLedgerConsumer>();
    x.AddConsumer<PaymentRefundedLedgerConsumer>();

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
            h.Username(rabbitMqConfig["UserName"]);
            h.Password(rabbitMqConfig["Password"]);
        });
        
        cfg.UseDelayedMessageScheduler();

        // Retry Policy for all consumers
        cfg.UseMessageRetry(r => r.Exponential(5, TimeSpan.FromSeconds(1), TimeSpan.FromSeconds(30), TimeSpan.FromSeconds(5)));

        cfg.ConfigureEndpoints(context);
    });
});

var host = builder.Build();
host.Run();
