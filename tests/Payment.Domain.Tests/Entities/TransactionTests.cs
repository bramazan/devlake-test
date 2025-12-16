using Payment.Domain.Entities;
using Payment.Domain.Enums;
using Payment.Domain.Events;
using System;
using System.Linq;
using Xunit;

namespace Payment.Domain.Tests.Entities;

public class TransactionTests
{
    [Fact]
    public void MarkAsCompleted_ShouldRaise_PaymentCompletedEvent()
    {
        // Arrange
        var transaction = new Transaction(
            Guid.NewGuid(),
            Guid.NewGuid(),
            "ORDER-123",
            100m,
            "TRY",
            OperationType.Sale,
            PaymentType.Non3D,
            PaymentMethod.CreditCard);

        // Act
        transaction.MarkAsCompleted(100m);

        // Assert
        Assert.Single(transaction.DomainEvents);
        var domainEvent = transaction.DomainEvents.First() as PaymentCompletedEvent;
        Assert.NotNull(domainEvent);
        Assert.Equal(transaction.Id, domainEvent.TransactionId);
        Assert.Equal(100m, domainEvent.Amount);
    }

    [Fact]
    public void MarkAsFailed_ShouldRaise_PaymentFailedEvent()
    {
        // Arrange
        var transaction = new Transaction(
            Guid.NewGuid(),
            Guid.NewGuid(),
            "ORDER-456",
            50m,
            "USD",
            OperationType.Sale,
            PaymentType.Non3D,
            PaymentMethod.CreditCard);

        // Act
        transaction.MarkAsFailed("ERR001", "Insufficient Funds");

        // Assert
        Assert.Single(transaction.DomainEvents);
        var domainEvent = transaction.DomainEvents.First() as PaymentFailedEvent;
        Assert.NotNull(domainEvent);
        Assert.Equal(transaction.Id, domainEvent.TransactionId);
        Assert.Equal("ERR001", domainEvent.ErrorCode);
        Assert.Equal("Insufficient Funds", domainEvent.ErrorMessage);
    }
}
