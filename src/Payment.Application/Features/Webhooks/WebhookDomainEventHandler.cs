using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Payment.Application.Interfaces;
using Payment.Domain.Common;
using Payment.Domain.Events;
using Payment.Domain.Entities;

namespace Payment.Application.Features.Webhooks;

public class WebhookDomainEventHandler : 
    INotificationHandler<PaymentCompletedEvent>,
    INotificationHandler<PaymentFailedEvent>,
    INotificationHandler<PaymentCreatedEvent>,
    INotificationHandler<PaymentRefundedEvent>
{
    private readonly IAppDbContext _dbContext;
    private readonly ILogger<WebhookDomainEventHandler> _logger;

    public WebhookDomainEventHandler(IAppDbContext dbContext, ILogger<WebhookDomainEventHandler> logger)
    {
        _dbContext = dbContext;
        _logger = logger;
    }

    public async Task Handle(PaymentCompletedEvent notification, CancellationToken cancellationToken)
    {
        var payload = new 
        {
            notification.TransactionId,
            notification.Amount,
            notification.Currency,
            Status = "Completed",
            notification.OccurredOn
        };

        await CreateOutboxMessage(
            "payment.succeeded",
            System.Text.Json.JsonSerializer.Serialize(payload),
            notification.MerchantId.ToString(),
            notification.OccurredOn,
            cancellationToken);
    }

    public async Task Handle(PaymentFailedEvent notification, CancellationToken cancellationToken)
    {
        var payload = new 
        {
            notification.TransactionId,
            notification.ErrorCode,
            notification.ErrorMessage,
            Status = "Failed",
            notification.OccurredOn
        };

        await CreateOutboxMessage(
            "payment.failed",
            System.Text.Json.JsonSerializer.Serialize(payload),
            notification.MerchantId.ToString(),
            notification.OccurredOn,
            cancellationToken);
    }

    public async Task Handle(PaymentCreatedEvent notification, CancellationToken cancellationToken)
    {
        var payload = new 
        {
            notification.TransactionId,
            notification.Amount,
            notification.Currency,
            notification.OrderId,
            Status = "Created",
            notification.OccurredOn
        };

        await CreateOutboxMessage(
            "payment.created",
            System.Text.Json.JsonSerializer.Serialize(payload),
            notification.MerchantId.ToString(),
            notification.OccurredOn,
            cancellationToken);
    }

    public async Task Handle(PaymentRefundedEvent notification, CancellationToken cancellationToken)
    {
        var payload = new 
        {
            notification.TransactionId,
            notification.Amount,
            notification.Currency,
            Status = "Refunded",
            notification.OccurredOn
        };

        await CreateOutboxMessage(
            "payment.refunded",
            System.Text.Json.JsonSerializer.Serialize(payload),
            notification.MerchantId.ToString(),
            notification.OccurredOn,
            cancellationToken);
    }

    private async Task CreateOutboxMessage(
        string eventType, 
        string payload, 
        string merchantId, 
        DateTime occurredOn, 
        CancellationToken cancellationToken)
    {
        var message = new WebhookOutboxMessage
        {
            Id = Guid.NewGuid(),
            OccurredOn = occurredOn,
            EventType = eventType,
            Payload = payload,
            MerchantId = merchantId,
            Status = WebhookStatus.Pending,
            RetryCount = 0
        };

        // Note: IAppDbContext definition of WebhookOutboxMessages will be used here.
        // If IAppDbContext doesn't expose DbSet directly, we might need to cast or rely on method injection.
        // However, standard DbContext usage via interface usually assumes DbSet properties.
        // Let's verify IAppDbContext first or assume generic Add (if available) or access via DbContext.
        // Since ApplicationDbContext implements IAppDbContext and has the DbSet, let's assume IAppDbContext needs update or we can cast.
        // Actually, let's verify IAppDbContext in the next step or just assume for now and fix if broken.
        // But better way is to use generic Set<T>() if interface supports it, or specific property.
        
        // Checking ApplicationDbContext, it has: public DbSet<WebhookOutboxMessage> WebhookOutboxMessages
        // I need to make sure IAppDbContext has it too.
        
        await _dbContext.WebhookOutboxMessages.AddAsync(message, cancellationToken);
        // SaveChanges is called by the command handler or global pipeline, but since this is an event handler running inside the same scope (usually),
        // we might rely on the main transaction. 
        // However, Domain Events usually run *before* SaveChanges in the BaseEntity implementation I saw earlier?
        // Let's re-read ApplicationDbContext.SaveChangesAsync.
    }
}
