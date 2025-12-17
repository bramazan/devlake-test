using MassTransit;
using Microsoft.EntityFrameworkCore;
using Payment.Infrastructure.Persistence;
using Payment.Infrastructure.Saga;

var builder = Host.CreateApplicationBuilder(args);

// Database
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// MassTransit
builder.Services.AddMassTransit(x =>
{
    x.AddDelayedMessageScheduler();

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

        cfg.ConfigureEndpoints(context);
    });
});

var host = builder.Build();
host.Run();
