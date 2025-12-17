using Payment.Domain.Entities;
using Payment.Domain.Enums;
using System;
using Xunit;

namespace Payment.Domain.Tests.Entities;

public class RefundTests
{
    [Fact]
    public void Constructor_ShouldInitializeWithPendingStatus()
    {
        // Arrange
        var transactionId = Guid.NewGuid();
        var amount = 100m;
        var currency = "TRY";
        var reason = "Customer request";

        // Act
        var refund = new Refund(transactionId, amount, currency, reason);

        // Assert
        Assert.Equal(transactionId, refund.TransactionId);
        Assert.Equal(amount, refund.Amount);
        Assert.Equal(currency, refund.Currency);
        Assert.Equal(reason, refund.Reason);
        Assert.Equal(RefundStatus.Pending, refund.Status);
        Assert.Null(refund.ProviderRefundId);
        Assert.Null(refund.CompletedAt);
        Assert.Null(refund.ErrorCode);
        Assert.Null(refund.ErrorMessage);
    }

    [Fact]
    public void MarkAsCompleted_WithPendingStatus_ShouldSucceed()
    {
        // Arrange
        var refund = new Refund(Guid.NewGuid(), 100m, "TRY", "Test");
        var providerRefundId = "REF123456";

        // Act
        refund.MarkAsCompleted(providerRefundId);

        // Assert
        Assert.Equal(RefundStatus.Completed, refund.Status);
        Assert.Equal(providerRefundId, refund.ProviderRefundId);
        Assert.NotNull(refund.CompletedAt);
    }

    [Fact]
    public void MarkAsCompleted_WithNonPendingStatus_ShouldThrowException()
    {
        // Arrange
        var refund = new Refund(Guid.NewGuid(), 100m, "TRY", "Test");
        refund.MarkAsCompleted("REF123");

        // Act & Assert
        var exception = Assert.Throws<InvalidOperationException>(() => 
            refund.MarkAsCompleted("REF456"));
        Assert.Contains("Cannot complete refund in status", exception.Message);
    }

    [Fact]
    public void MarkAsFailed_WithPendingStatus_ShouldSucceed()
    {
        // Arrange
        var refund = new Refund(Guid.NewGuid(), 100m, "TRY", "Test");
        var errorCode = "ERR001";
        var errorMessage = "Bank declined refund";

        // Act
        refund.MarkAsFailed(errorCode, errorMessage);

        // Assert
        Assert.Equal(RefundStatus.Failed, refund.Status);
        Assert.Equal(errorCode, refund.ErrorCode);
        Assert.Equal(errorMessage, refund.ErrorMessage);
        Assert.Null(refund.ProviderRefundId);
        Assert.Null(refund.CompletedAt);
    }

    [Fact]
    public void MarkAsFailed_WithNonPendingStatus_ShouldThrowException()
    {
        // Arrange
        var refund = new Refund(Guid.NewGuid(), 100m, "TRY", "Test");
        refund.MarkAsFailed("ERR001", "Failed");

        // Act & Assert
        var exception = Assert.Throws<InvalidOperationException>(() => 
            refund.MarkAsFailed("ERR002", "Another error"));
        Assert.Contains("Cannot fail refund in status", exception.Message);
    }

    [Fact]
    public void MarkAsFailed_AfterCompleted_ShouldThrowException()
    {
        // Arrange
        var refund = new Refund(Guid.NewGuid(), 100m, "TRY", "Test");
        refund.MarkAsCompleted("REF123");

        // Act & Assert
        var exception = Assert.Throws<InvalidOperationException>(() => 
            refund.MarkAsFailed("ERR001", "Cannot fail"));
        Assert.Contains("Cannot fail refund in status", exception.Message);
    }
}
