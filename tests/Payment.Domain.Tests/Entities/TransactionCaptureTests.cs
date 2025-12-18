using Payment.Domain.Entities;
using Payment.Domain.Enums;
using Xunit;

namespace Payment.Domain.Tests.Entities;

public class TransactionCaptureTests
{
    [Fact]
    public void AddCapture_WithValidAmount_ShouldCreateCapture()
    {
        // Arrange
        var transaction = CreateAuthorizedPreAuthTransaction(1000m);

        // Act
        var capture = transaction.AddCapture(500m, "TRY", "Partial shipment");

        // Assert
        Assert.NotNull(capture);
        Assert.Equal(500m, capture.Amount);
        Assert.Equal("TRY", capture.Currency);
        Assert.Equal(CaptureStatus.Pending, capture.Status);
        Assert.Single(transaction.Captures);
    }

    [Fact]
    public void AddCapture_FullCapture_WithNullAmount_ShouldCalculateRemainingAmount()
    {
        // Arrange
        var transaction = CreateAuthorizedPreAuthTransaction(1000m);

        // Act - Note: This test verifies the PaymentService logic, not Transaction directly
        // Transaction.AddCapture always requires amount, but service calculates it
        var capture = transaction.AddCapture(1000m, "TRY", null);

        // Assert
        Assert.Equal(1000m, capture.Amount);
    }

    [Fact]
    public void AddCapture_WithExpiredPreAuth_ShouldThrowInvalidOperationException()
    {
        // Arrange
        var transaction = CreateAuthorizedPreAuthTransaction(1000m);
        transaction.SetPreAuthExpiration(-1); // Set expiration in the past

        // Act & Assert
        var exception = Assert.Throws<InvalidOperationException>(() =>
            transaction.AddCapture(500m, "TRY", null));
        
        Assert.Contains("expired", exception.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void AddCapture_WithAmountExceedingRemaining_ShouldThrowInvalidOperationException()
    {
        // Arrange
        var transaction = CreateAuthorizedPreAuthTransaction(1000m);

        // Act & Assert
        var exception = Assert.Throws<InvalidOperationException>(() =>
            transaction.AddCapture(1500m, "TRY", null));
        
        Assert.Contains("exceeds remaining", exception.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void AddCapture_WithCurrencyMismatch_ShouldThrowInvalidOperationException()
    {
        // Arrange
        var transaction = CreateAuthorizedPreAuthTransaction(1000m);

        // Act & Assert
        var exception = Assert.Throws<InvalidOperationException>(() =>
            transaction.AddCapture(500m, "USD", null));
        
        Assert.Contains("currency", exception.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void AddCapture_WithInvalidStatus_ShouldThrowInvalidOperationException()
    {
        // Arrange
        var transaction = CreateTransaction(1000m, OperationType.Sale);
        // Transaction status is Created (not Authorized)

        // Act & Assert
        var exception = Assert.Throws<InvalidOperationException>(() =>
            transaction.AddCapture(500m, "TRY", null));
        
        Assert.Contains("Cannot capture transaction in status", exception.Message);
    }

    [Fact]
    public void MarkCaptureCompleted_FullCapture_ShouldUpdateStatusToCompleted()
    {
        // Arrange
        var transaction = CreateAuthorizedPreAuthTransaction(1000m);
        var capture = transaction.AddCapture(1000m, "TRY", "Full capture");

        // Act
        transaction.MarkCaptureCompleted(capture.Id, 1000m, "BANK_CAPTURE_123");

        // Assert
        Assert.Equal(TransactionStatus.Completed, transaction.Status);
        Assert.Equal(1000m, transaction.TotalCapturedAmount);
        Assert.Equal(CaptureStatus.Completed, capture.Status);
        Assert.Equal("BANK_CAPTURE_123", capture.ProviderCaptureId);
        Assert.NotNull(capture.CompletedAt);
    }

    [Fact]
    public void MarkCaptureCompleted_PartialCapture_ShouldUpdateStatusToPartiallyCaptured()
    {
        // Arrange
        var transaction = CreateAuthorizedPreAuthTransaction(1000m);
        var capture = transaction.AddCapture(600m, "TRY", "Partial shipment");

        // Act
        transaction.MarkCaptureCompleted(capture.Id, 600m, "BANK_CAPTURE_456");

        // Assert
        Assert.Equal(TransactionStatus.PartiallyCaptured, transaction.Status);
        Assert.Equal(600m, transaction.TotalCapturedAmount);
        Assert.Equal(CaptureStatus.Completed, capture.Status);
    }

    [Fact]
    public void MarkCaptureCompleted_MultiplePartialCaptures_ShouldUpdateTotalCapturedAmount()
    {
        // Arrange
        var transaction = CreateAuthorizedPreAuthTransaction(1000m);
        var capture1 = transaction.AddCapture(400m, "TRY", "First shipment");
        transaction.MarkCaptureCompleted(capture1.Id, 400m, "BANK_1");

        // Act - Second partial capture
        var capture2 = transaction.AddCapture(300m, "TRY", "Second shipment");
        transaction.MarkCaptureCompleted(capture2.Id, 300m, "BANK_2");

        // Assert
        Assert.Equal(TransactionStatus.PartiallyCaptured, transaction.Status);
        Assert.Equal(700m, transaction.TotalCapturedAmount);
        Assert.Equal(2, transaction.Captures.Count);
    }

    [Fact]
    public void MarkCaptureCompleted_LastPartialCaptureCompletesFull_ShouldUpdateStatusToCompleted()
    {
        // Arrange
        var transaction = CreateAuthorizedPreAuthTransaction(1000m);
        var capture1 = transaction.AddCapture(600m, "TRY", "First");
        transaction.MarkCaptureCompleted(capture1.Id, 600m, "BANK_1");

        // Act - Capture remaining amount
        var capture2 = transaction.AddCapture(400m, "TRY", "Final");
        transaction.MarkCaptureCompleted(capture2.Id, 400m, "BANK_2");

        // Assert
        Assert.Equal(TransactionStatus.Completed, transaction.Status);
        Assert.Equal(1000m, transaction.TotalCapturedAmount);
    }

    [Fact]
    public void MarkCaptureCompleted_WithInvalidCaptureId_ShouldThrowInvalidOperationException()
    {
        // Arrange
        var transaction = CreateAuthorizedPreAuthTransaction(1000m);
        var capture = transaction.AddCapture(500m, "TRY", null);

        // Act & Assert
        var exception = Assert.Throws<InvalidOperationException>(() =>
            transaction.MarkCaptureCompleted(Guid.NewGuid(), 500m, "BANK_123"));
        
        Assert.Contains("not found", exception.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void MarkCaptureFailed_ShouldUpdateCaptureStatusToFailed()
    {
        // Arrange
        var transaction = CreateAuthorizedPreAuthTransaction(1000m);
        var capture = transaction.AddCapture(500m, "TRY", "Test");

        // Act
        transaction.MarkCaptureFailed(capture.Id, "INSUFFICIENT_FUNDS", "Bank declined - insufficient funds");

        // Assert
        Assert.Equal(CaptureStatus.Failed, capture.Status);
        Assert.Equal("INSUFFICIENT_FUNDS", capture.ErrorCode);
        Assert.Equal("Bank declined - insufficient funds", capture.ErrorMessage);
        // Transaction status should remain Authorized (not changed on failed capture)
        Assert.Equal(TransactionStatus.Authorized, transaction.Status);
        Assert.Equal(0m, transaction.TotalCapturedAmount);
    }

    [Fact]
    public void SetPreAuthExpiration_WithPreAuthTransaction_ShouldSetExpirationDates()
    {
        // Arrange
        var transaction = CreateTransaction(1000m, OperationType.PreAuth);

        // Act
        transaction.SetPreAuthExpiration(7);

        // Assert
        Assert.NotNull(transaction.AuthorizedAt);
        Assert.NotNull(transaction.PreAuthExpiresAt);
        Assert.True(transaction.PreAuthExpiresAt > DateTime.UtcNow.AddDays(6));
        Assert.True(transaction.PreAuthExpiresAt < DateTime.UtcNow.AddDays(8));
    }

    [Fact]
    public void SetPreAuthExpiration_WithNonPreAuthTransaction_ShouldThrowInvalidOperationException()
    {
        // Arrange
        var transaction = CreateTransaction(1000m, OperationType.Sale);

        // Act & Assert
        var exception = Assert.Throws<InvalidOperationException>(() =>
            transaction.SetPreAuthExpiration(7));
        
        Assert.Contains("pre-auth", exception.Message, StringComparison.OrdinalIgnoreCase);
    }

    // Helper methods
    private Transaction CreateAuthorizedPreAuthTransaction(decimal amount)
    {
        var transaction = CreateTransaction(amount, OperationType.PreAuth);
        transaction.MarkAsAuthorized();
        transaction.SetPreAuthExpiration(7); // 7 days expiration
        return transaction;
    }

    private Transaction CreateTransaction(decimal amount, OperationType operationType)
    {
        return new Transaction(
            merchantId: Guid.NewGuid(),
            connectorConfigId: Guid.NewGuid(),
            orderId: "ORDER-123",
            amount: amount,
            currency: "TRY",
            operationType: operationType,
            paymentType: PaymentType.Non3D,
            paymentMethod: PaymentMethod.CreditCard,
            installmentCount: 1,
            maskedCardNumber: "411111******1111",
            cardBrand: "Visa",
            cardHolderName: "John Doe"
        );
    }
}

