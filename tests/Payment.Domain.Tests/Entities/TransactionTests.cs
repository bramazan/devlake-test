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

    #region Refund Tests

    [Fact]
    public void AddRefund_WithCompletedTransaction_ShouldSucceed()
    {
        // Arrange
        var transaction = CreateCompletedTransaction(500m, "TRY");
        
        // Act
        var refund = transaction.AddRefund(150m, "TRY", "Customer request");

        // Assert
        Assert.NotNull(refund);
        Assert.Equal(150m, refund.Amount);
        Assert.Equal("TRY", refund.Currency);
        Assert.Equal("Customer request", refund.Reason);
        Assert.Equal(RefundStatus.Pending, refund.Status);
        Assert.Single(transaction.Refunds);
    }

    [Fact]
    public void AddRefund_WithNonCompletedTransaction_ShouldThrowException()
    {
        // Arrange
        var transaction = new Transaction(
            Guid.NewGuid(),
            Guid.NewGuid(),
            "ORDER-001",
            100.00m,
            "TRY",
            OperationType.Sale,
            PaymentType.Non3D,
            PaymentMethod.CreditCard,
            1,
            null,
            null,
            null,
            "411111******1111",
            "Visa",
            "John Doe"
        );
        // Transaction is Created, not Completed

        // Act & Assert
        var exception = Assert.Throws<InvalidOperationException>(() => 
            transaction.AddRefund(50m, "TRY", "Test"));
        Assert.Contains("Cannot refund transaction in status", exception.Message);
    }

    [Fact]
    public void AddRefund_ExceedingRemainingAmount_ShouldThrowException()
    {
        // Arrange
        var transaction = CreateCompletedTransaction(100m, "TRY");
        
        // Act & Assert
        var exception = Assert.Throws<InvalidOperationException>(() => 
            transaction.AddRefund(150m, "TRY", "Test"));
        Assert.Contains("exceeds remaining amount", exception.Message);
    }

    [Fact]
    public void AddRefund_WithMismatchedCurrency_ShouldThrowException()
    {
        // Arrange
        var transaction = CreateCompletedTransaction(100m, "TRY");
        
        // Act & Assert
        var exception = Assert.Throws<InvalidOperationException>(() => 
            transaction.AddRefund(50m, "USD", "Test"));
        Assert.Contains("must match transaction currency", exception.Message);
    }

    [Fact]
    public void AddRefund_MultiplePartialRefunds_ShouldSucceed()
    {
        // Arrange
        var transaction = CreateCompletedTransaction(500m, "TRY");
        
        // Act
        var refund1 = transaction.AddRefund(150m, "TRY", "First partial");
        transaction.MarkRefundCompleted(refund1.Id, 150m, "REF001");
        
        var refund2 = transaction.AddRefund(200m, "TRY", "Second partial");
        transaction.MarkRefundCompleted(refund2.Id, 200m, "REF002");

        // Assert
        Assert.Equal(2, transaction.Refunds.Count);
        Assert.Equal(350m, transaction.TotalRefundedAmount);
        Assert.Equal(TransactionStatus.PartiallyRefunded, transaction.Status);
    }

    [Fact]
    public void AddRefund_AfterPartialRefund_ExceedingRemaining_ShouldThrowException()
    {
        // Arrange
        var transaction = CreateCompletedTransaction(500m, "TRY");
        var refund1 = transaction.AddRefund(300m, "TRY", "First partial");
        transaction.MarkRefundCompleted(refund1.Id, 300m, "REF001");
        
        // Act & Assert - Remaining is 200, trying to refund 250
        var exception = Assert.Throws<InvalidOperationException>(() => 
            transaction.AddRefund(250m, "TRY", "Too much"));
        Assert.Contains("exceeds remaining amount", exception.Message);
    }

    [Fact]
    public void MarkRefundCompleted_WithPartialRefund_ShouldUpdateStatusToPartiallyRefunded()
    {
        // Arrange
        var transaction = CreateCompletedTransaction(500m, "TRY");
        var refund = transaction.AddRefund(150m, "TRY", "Partial refund");

        // Act
        transaction.MarkRefundCompleted(refund.Id, 150m, "PROVIDER_REF_123");

        // Assert
        Assert.Equal(TransactionStatus.PartiallyRefunded, transaction.Status);
        Assert.Equal(150m, transaction.TotalRefundedAmount);
        Assert.Equal(RefundStatus.Completed, refund.Status);
        Assert.Equal("PROVIDER_REF_123", refund.ProviderRefundId);
        Assert.NotNull(refund.CompletedAt);
    }

    [Fact]
    public void MarkRefundCompleted_WithFullRefund_ShouldUpdateStatusToRefunded()
    {
        // Arrange
        var transaction = CreateCompletedTransaction(500m, "TRY");
        var refund = transaction.AddRefund(500m, "TRY", "Full refund");

        // Act
        transaction.MarkRefundCompleted(refund.Id, 500m, "PROVIDER_REF_123");

        // Assert
        Assert.Equal(TransactionStatus.Refunded, transaction.Status);
        Assert.Equal(500m, transaction.TotalRefundedAmount);
        Assert.Equal(RefundStatus.Completed, refund.Status);
    }

    [Fact]
    public void MarkRefundCompleted_ShouldRaise_PaymentRefundedEvent()
    {
        // Arrange
        var transaction = CreateCompletedTransaction(500m, "TRY");
        var refund = transaction.AddRefund(150m, "TRY", "Test refund");
        transaction.ClearDomainEvents(); // Clear completed event

        // Act
        transaction.MarkRefundCompleted(refund.Id, 150m, "PROVIDER_REF_123");

        // Assert
        Assert.Single(transaction.DomainEvents);
        var domainEvent = transaction.DomainEvents.First() as PaymentRefundedEvent;
        Assert.NotNull(domainEvent);
        Assert.Equal(transaction.Id, domainEvent.TransactionId);
        Assert.Equal(refund.Id, domainEvent.RefundId);
        Assert.Equal(150m, domainEvent.Amount);
        Assert.Equal("TRY", domainEvent.Currency);
        Assert.False(domainEvent.IsFullRefund);
        Assert.Equal("Test refund", domainEvent.Reason);
    }

    [Fact]
    public void MarkRefundCompleted_WithFullAmount_ShouldRaiseEventWithIsFullRefundTrue()
    {
        // Arrange
        var transaction = CreateCompletedTransaction(500m, "TRY");
        var refund = transaction.AddRefund(500m, "TRY", "Full refund");
        transaction.ClearDomainEvents();

        // Act
        transaction.MarkRefundCompleted(refund.Id, 500m, "PROVIDER_REF_123");

        // Assert
        var domainEvent = transaction.DomainEvents.First() as PaymentRefundedEvent;
        Assert.NotNull(domainEvent);
        Assert.True(domainEvent.IsFullRefund);
    }

    [Fact]
    public void MarkRefundCompleted_WithNonExistentRefundId_ShouldThrowException()
    {
        // Arrange
        var transaction = CreateCompletedTransaction(500m, "TRY");
        var nonExistentRefundId = Guid.NewGuid();

        // Act & Assert
        var exception = Assert.Throws<InvalidOperationException>(() => 
            transaction.MarkRefundCompleted(nonExistentRefundId, 100m, "REF123"));
        Assert.Contains("not found", exception.Message);
    }

    [Fact]
    public void MarkRefundFailed_ShouldUpdateRefundWithError()
    {
        // Arrange
        var transaction = CreateCompletedTransaction(500m, "TRY");
        var refund = transaction.AddRefund(150m, "TRY", "Test refund");

        // Act
        transaction.MarkRefundFailed(refund.Id, "ERR_REFUND_DECLINED", "Bank declined refund");

        // Assert
        Assert.Equal(RefundStatus.Failed, refund.Status);
        Assert.Equal("ERR_REFUND_DECLINED", refund.ErrorCode);
        Assert.Equal("Bank declined refund", refund.ErrorMessage);
        Assert.Equal(0m, transaction.TotalRefundedAmount);
        Assert.Equal(TransactionStatus.Completed, transaction.Status);
    }

    [Fact]
    public void MarkRefundFailed_WithNonExistentRefundId_ShouldThrowException()
    {
        // Arrange
        var transaction = CreateCompletedTransaction(500m, "TRY");
        var nonExistentRefundId = Guid.NewGuid();

        // Act & Assert
        var exception = Assert.Throws<InvalidOperationException>(() => 
            transaction.MarkRefundFailed(nonExistentRefundId, "ERR001", "Error"));
        Assert.Contains("not found", exception.Message);
    }

    #endregion

    // Helper method to create a completed transaction for refund testing
    private Transaction CreateCompletedTransaction(decimal amount, string currency)
    {
        var transaction = new Transaction(
            Guid.NewGuid(),
            Guid.NewGuid(),
            $"ORDER-{Guid.NewGuid().ToString("N").Substring(0, 8)}",
            amount,
            currency,
            OperationType.Sale,
            PaymentType.Non3D,
            PaymentMethod.CreditCard);
        
        transaction.MarkAsCompleted(amount);
        transaction.ClearDomainEvents(); // Clear the PaymentCompletedEvent for cleaner test assertions
        
        return transaction;
    }
}
