using Payment.Domain.Entities;
using Payment.Domain.Enums;
using Xunit;

namespace Payment.Domain.Tests.Entities;

public class CaptureEntityTests
{
    [Fact]
    public void Constructor_WithValidParameters_ShouldCreateCaptureInPendingStatus()
    {
        // Arrange
        var transactionId = Guid.NewGuid();
        var amount = 500m;
        var currency = "TRY";
        var reason = "Partial shipment";

        // Act
        var capture = new Capture(transactionId, amount, currency, reason);

        // Assert
        Assert.Equal(transactionId, capture.TransactionId);
        Assert.Equal(amount, capture.Amount);
        Assert.Equal(currency, capture.Currency);
        Assert.Equal(reason, capture.Reason);
        Assert.Equal(CaptureStatus.Pending, capture.Status);
        Assert.Null(capture.ProviderCaptureId);
        Assert.Null(capture.CompletedAt);
        Assert.Null(capture.ErrorCode);
        Assert.Null(capture.ErrorMessage);
    }

    [Fact]
    public void MarkAsCompleted_FromPendingStatus_ShouldUpdateToCompleted()
    {
        // Arrange
        var capture = CreatePendingCapture();
        var providerCaptureId = "BANK_CAPTURE_12345";
        var beforeCompletion = DateTime.UtcNow;

        // Act
        capture.MarkAsCompleted(providerCaptureId);

        // Assert
        Assert.Equal(CaptureStatus.Completed, capture.Status);
        Assert.Equal(providerCaptureId, capture.ProviderCaptureId);
        Assert.NotNull(capture.CompletedAt);
        Assert.True(capture.CompletedAt >= beforeCompletion);
        Assert.True(capture.CompletedAt <= DateTime.UtcNow);
    }

    [Fact]
    public void MarkAsCompleted_FromNonPendingStatus_ShouldThrowInvalidOperationException()
    {
        // Arrange
        var capture = CreatePendingCapture();
        capture.MarkAsCompleted("BANK_123"); // First completion

        // Act & Assert
        var exception = Assert.Throws<InvalidOperationException>(() =>
            capture.MarkAsCompleted("BANK_456")); // Try to complete again
        
        Assert.Contains("Cannot complete capture in status", exception.Message);
    }

    [Fact]
    public void MarkAsFailed_FromPendingStatus_ShouldUpdateToFailed()
    {
        // Arrange
        var capture = CreatePendingCapture();
        var errorCode = "INSUFFICIENT_FUNDS";
        var errorMessage = "Card has insufficient funds";

        // Act
        capture.MarkAsFailed(errorCode, errorMessage);

        // Assert
        Assert.Equal(CaptureStatus.Failed, capture.Status);
        Assert.Equal(errorCode, capture.ErrorCode);
        Assert.Equal(errorMessage, capture.ErrorMessage);
        Assert.Null(capture.ProviderCaptureId);
        Assert.Null(capture.CompletedAt);
    }

    [Fact]
    public void MarkAsFailed_FromNonPendingStatus_ShouldThrowInvalidOperationException()
    {
        // Arrange
        var capture = CreatePendingCapture();
        capture.MarkAsFailed("ERROR_1", "First error"); // First failure

        // Act & Assert
        var exception = Assert.Throws<InvalidOperationException>(() =>
            capture.MarkAsFailed("ERROR_2", "Second error")); // Try to fail again
        
        Assert.Contains("Cannot mark capture as failed in status", exception.Message);
    }

    [Fact]
    public void Constructor_WithNullReason_ShouldAllowNullReason()
    {
        // Arrange & Act
        var capture = new Capture(
            Guid.NewGuid(),
            100m,
            "TRY",
            null); // null reason is optional

        // Assert
        Assert.Null(capture.Reason);
        Assert.Equal(CaptureStatus.Pending, capture.Status);
    }

    [Fact]
    public void MarkAsCompleted_WithNullProviderCaptureId_ShouldAllowNull()
    {
        // Arrange
        var capture = CreatePendingCapture();

        // Act
        capture.MarkAsCompleted(null); // Some banks may not return capture ID

        // Assert
        Assert.Equal(CaptureStatus.Completed, capture.Status);
        Assert.Null(capture.ProviderCaptureId);
        Assert.NotNull(capture.CompletedAt);
    }

    // Helper method
    private Capture CreatePendingCapture()
    {
        return new Capture(
            Guid.NewGuid(),
            500m,
            "TRY",
            "Test capture"
        );
    }
}
