using MediatR;
using Microsoft.Extensions.Logging;
using Payment.Domain.Events;

namespace Payment.Application.Features.Webhooks;

/// <summary>
/// Handles payment domain events for webhook notifications.
/// TODO: Implement actual webhook delivery mechanism when needed.
/// </summary>
public class WebhookDomainEventHandler : 
    INotificationHandler<PaymentCompletedEvent>,
    INotificationHandler<PaymentFailedEvent>,
    INotificationHandler<PaymentCreatedEvent>,
    INotificationHandler<PaymentRefundedEvent>
{
    private readonly ILogger<WebhookDomainEventHandler> _logger;

    public WebhookDomainEventHandler(ILogger<WebhookDomainEventHandler> logger)
    {
        _logger = logger;
    }

    public Task Handle(PaymentCompletedEvent notification, CancellationToken cancellationToken)
    {
        _logger.LogInformation(
            "Webhook event: payment.succeeded - TransactionId: {TransactionId}, Amount: {Amount} {Currency}",
            notification.TransactionId,
            notification.Amount,
            notification.Currency);
        
        return Task.CompletedTask;
    }

    public Task Handle(PaymentFailedEvent notification, CancellationToken cancellationToken)
    {
        _logger.LogInformation(
            "Webhook event: payment.failed - TransactionId: {TransactionId}, Error: {ErrorCode}",
            notification.TransactionId,
            notification.ErrorCode);
        
        return Task.CompletedTask;
    }

    public Task Handle(PaymentCreatedEvent notification, CancellationToken cancellationToken)
    {
        _logger.LogInformation(
            "Webhook event: payment.created - TransactionId: {TransactionId}, BasketId: {BasketId}",
            notification.TransactionId,
            notification.BasketId);
        
        return Task.CompletedTask;
    }

    public Task Handle(PaymentRefundedEvent notification, CancellationToken cancellationToken)
    {
        _logger.LogInformation(
            "Webhook event: payment.refunded - TransactionId: {TransactionId}, Amount: {Amount}",
            notification.TransactionId,
            notification.Amount);
        
        return Task.CompletedTask;
    }
}

