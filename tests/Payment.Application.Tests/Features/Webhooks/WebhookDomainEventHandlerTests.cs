using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using Payment.Application.Features.Webhooks;
using Payment.Application.Interfaces;
using Payment.Domain.Entities;
using Payment.Domain.Events;

namespace Payment.Application.Tests.Features.Webhooks;

public class WebhookDomainEventHandlerTests
{
    private readonly Mock<IAppDbContext> _mockDbContext;
    private readonly Mock<ILogger<WebhookDomainEventHandler>> _mockLogger;
    private readonly Mock<DbSet<WebhookOutboxMessage>> _mockDbSet;
    private readonly List<WebhookOutboxMessage> _addedMessages;
    private readonly WebhookDomainEventHandler _handler;

    public WebhookDomainEventHandlerTests()
    {
        _mockDbContext = new Mock<IAppDbContext>();
        _mockLogger = new Mock<ILogger<WebhookDomainEventHandler>>();
        _mockDbSet = new Mock<DbSet<WebhookOutboxMessage>>();
        _addedMessages = new List<WebhookOutboxMessage>();

        _mockDbSet.Setup(d => d.AddAsync(It.IsAny<WebhookOutboxMessage>(), It.IsAny<CancellationToken>()))
            .Callback<WebhookOutboxMessage, CancellationToken>((msg, ct) => _addedMessages.Add(msg))
            .ReturnsAsync((WebhookOutboxMessage msg, CancellationToken ct) => null!);

        _mockDbContext.Setup(c => c.WebhookOutboxMessages).Returns(_mockDbSet.Object);

        _handler = new WebhookDomainEventHandler(_mockDbContext.Object, _mockLogger.Object);
    }

    [Fact]
    public async Task Handle_PaymentCreatedEvent_CreatesOutboxMessage()
    {
        // Arrange
        var transactionId = Guid.NewGuid();
        var merchantId = Guid.NewGuid();
        var evt = new PaymentCreatedEvent(transactionId, merchantId, 100.50m, "TRY", "ORD-123");

        // Act
        await _handler.Handle(evt, CancellationToken.None);

        // Assert
        Assert.Single(_addedMessages);
        var message = _addedMessages.First();
        Assert.Equal("payment.created", message.EventType);
        Assert.Equal(merchantId.ToString(), message.MerchantId);
        Assert.Equal(WebhookStatus.Pending, message.Status);
        Assert.Equal(0, message.RetryCount);
        Assert.Contains("\"Status\":\"Created\"", message.Payload);
        Assert.Contains(transactionId.ToString(), message.Payload);
    }

    [Fact]
    public async Task Handle_PaymentCompletedEvent_CreatesOutboxMessage()
    {
        // Arrange
        var transactionId = Guid.NewGuid();
        var merchantId = Guid.NewGuid();
        var evt = new PaymentCompletedEvent(transactionId, merchantId, 200.00m, "USD");

        // Act
        await _handler.Handle(evt, CancellationToken.None);

        // Assert
        Assert.Single(_addedMessages);
        var message = _addedMessages.First();
        Assert.Equal("payment.succeeded", message.EventType);
        Assert.Equal(merchantId.ToString(), message.MerchantId);
        Assert.Equal(WebhookStatus.Pending, message.Status);
        Assert.Contains("\"Status\":\"Completed\"", message.Payload);
        Assert.Contains("\"Amount\":200", message.Payload);
    }

    [Fact]
    public async Task Handle_PaymentFailedEvent_CreatesOutboxMessage()
    {
        // Arrange
        var transactionId = Guid.NewGuid();
        var merchantId = Guid.NewGuid();
        var evt = new PaymentFailedEvent(transactionId, merchantId, "DECLINED", "Card was declined");

        // Act
        await _handler.Handle(evt, CancellationToken.None);

        // Assert
        Assert.Single(_addedMessages);
        var message = _addedMessages.First();
        Assert.Equal("payment.failed", message.EventType);
        Assert.Equal(merchantId.ToString(), message.MerchantId);
        Assert.Equal(WebhookStatus.Pending, message.Status);
        Assert.Contains("\"Status\":\"Failed\"", message.Payload);
        Assert.Contains("\"ErrorCode\":\"DECLINED\"", message.Payload);
        Assert.Contains("\"ErrorMessage\":\"Card was declined\"", message.Payload);
    }

    [Fact]
    public async Task Handle_PaymentRefundedEvent_CreatesOutboxMessage()
    {
        // Arrange
        var transactionId = Guid.NewGuid();
        var merchantId = Guid.NewGuid();
        var evt = new PaymentRefundedEvent(
            TransactionId: transactionId,
            RefundId: Guid.NewGuid(),
            MerchantId: merchantId,
            Amount: 50.00m,
            Currency: "EUR",
            IsFullRefund: false,
            Reason: "Customer request",
            OccurredOn: DateTime.UtcNow);

        // Act
        await _handler.Handle(evt, CancellationToken.None);

        // Assert
        Assert.Single(_addedMessages);
        var message = _addedMessages.First();
        Assert.Equal("payment.refunded", message.EventType);
        Assert.Equal(merchantId.ToString(), message.MerchantId);
        Assert.Equal(WebhookStatus.Pending, message.Status);
        Assert.Contains("\"Status\":\"Refunded\"", message.Payload);
        Assert.Contains("\"Amount\":50", message.Payload);
        Assert.Contains("\"Currency\":\"EUR\"", message.Payload);
    }

    [Fact]
    public async Task Handle_AllEvents_SetsCorrectOccurredOn()
    {
        // Arrange
        var transactionId = Guid.NewGuid();
        var merchantId = Guid.NewGuid();
        var createdEvent = new PaymentCreatedEvent(transactionId, merchantId, 100m, "TRY", "ORD-1");

        // Act
        await _handler.Handle(createdEvent, CancellationToken.None);

        // Assert
        var message = _addedMessages.First();
        Assert.True(message.OccurredOn <= DateTime.UtcNow);
        Assert.True(message.OccurredOn > DateTime.UtcNow.AddSeconds(-5)); // Within last 5 seconds
    }

    [Fact]
    public async Task Handle_MultipleEvents_CreatesMultipleMessages()
    {
        // Arrange
        var merchantId = Guid.NewGuid();
        var createdEvent = new PaymentCreatedEvent(Guid.NewGuid(), merchantId, 100m, "TRY", "ORD-1");
        var completedEvent = new PaymentCompletedEvent(Guid.NewGuid(), merchantId, 100m, "TRY");
        var failedEvent = new PaymentFailedEvent(Guid.NewGuid(), merchantId, "ERR", "Error");
        var refundedEvent = new PaymentRefundedEvent(
            TransactionId: Guid.NewGuid(),
            RefundId: Guid.NewGuid(),
            MerchantId: merchantId,
            Amount: 50m,
            Currency: "TRY",
            IsFullRefund: false,
            Reason: null,
            OccurredOn: DateTime.UtcNow);

        // Act
        await _handler.Handle(createdEvent, CancellationToken.None);
        await _handler.Handle(completedEvent, CancellationToken.None);
        await _handler.Handle(failedEvent, CancellationToken.None);
        await _handler.Handle(refundedEvent, CancellationToken.None);

        // Assert
        Assert.Equal(4, _addedMessages.Count);
        Assert.Contains(_addedMessages, m => m.EventType == "payment.created");
        Assert.Contains(_addedMessages, m => m.EventType == "payment.succeeded");
        Assert.Contains(_addedMessages, m => m.EventType == "payment.failed");
        Assert.Contains(_addedMessages, m => m.EventType == "payment.refunded");
    }
}
