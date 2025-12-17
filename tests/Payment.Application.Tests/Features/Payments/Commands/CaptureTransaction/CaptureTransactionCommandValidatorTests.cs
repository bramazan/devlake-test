using FluentValidation.TestHelper;
using Payment.Application.Features.Payments.Commands.CaptureTransaction;
using Xunit;

namespace Payment.Application.Tests.Features.Payments.Commands.CaptureTransaction;

public class CaptureTransactionCommandValidatorTests
{
    private readonly CaptureTransactionCommandValidator _validator;

    public CaptureTransactionCommandValidatorTests()
    {
        _validator = new CaptureTransactionCommandValidator();
    }

    [Fact]
    public void Validate_WithValidCommand_ShouldNotHaveValidationErrors()
    {
        // Arrange
        var command = new CaptureTransactionCommand(
            TransactionId: Guid.NewGuid(),
            Amount: 500m,
            Currency: "TRY",
            Reason: "Partial shipment",
            Metadata: null
        );

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Validate_WithNullAmount_ShouldNotHaveValidationErrors()
    {
        // Arrange - null amount means full capture
        var command = new CaptureTransactionCommand(
            TransactionId: Guid.NewGuid(),
            Amount: null,
            Currency: null,
            Reason: null,
            Metadata: null
        );

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Validate_WithEmptyTransactionId_ShouldHaveValidationError()
    {
        // Arrange
        var command = new CaptureTransactionCommand(
            TransactionId: Guid.Empty,
            Amount: 500m,
            Currency: "TRY",
            Reason: null,
            Metadata: null
        );

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldHaveValidationErrorFor(c => c.TransactionId)
            .WithErrorMessage("TransactionId is required.");
    }

    [Fact]
    public void Validate_WithZeroAmount_ShouldHaveValidationError()
    {
        // Arrange
        var command = new CaptureTransactionCommand(
            TransactionId: Guid.NewGuid(),
            Amount: 0m,
            Currency: "TRY",
            Reason: null,
            Metadata: null
        );

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        // Note: FluentValidation validates nested nullable properties with "Amount.Value" path
        Assert.False(result.IsValid);
    }

    [Fact]
    public void Validate_WithNegativeAmount_ShouldHaveValidationError()
    {
        // Arrange
        var command = new CaptureTransactionCommand(
            TransactionId: Guid.NewGuid(),
            Amount: -100m,
            Currency: "TRY",
            Reason: null,
            Metadata: null
        );

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        Assert.False(result.IsValid);
    }

    [Fact]
    public void Validate_WithInvalidCurrencyLength_ShouldHaveValidationError()
    {
        // Arrange
        var command = new CaptureTransactionCommand(
            TransactionId: Guid.NewGuid(),
            Amount: 500m,
            Currency: "US", // Only 2 characters
            Reason: null,
            Metadata: null
        );

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldHaveValidationErrorFor(c => c.Currency)
            .WithErrorMessage("Currency must be a 3-letter ISO code.");
    }

    [Fact]
    public void Validate_WithReasonExceedingMaxLength_ShouldHaveValidationError()
    {
        // Arrange
        var longReason = new string('A', 501); // 501 characters
        var command = new CaptureTransactionCommand(
            TransactionId: Guid.NewGuid(),
            Amount: 500m,
            Currency: "TRY",
            Reason: longReason,
            Metadata: null
        );

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldHaveValidationErrorFor(c => c.Reason)
            .WithErrorMessage("Reason must not exceed 500 characters.");
    }

    [Fact]
    public void Validate_WithValidReason_MaxLength_ShouldNotHaveValidationErrors()
    {
        // Arrange
        var maxLengthReason = new string('A', 500); // Exactly 500 characters
        var command = new CaptureTransactionCommand(
            TransactionId: Guid.NewGuid(),
            Amount: 500m,
            Currency: "TRY",
            Reason: maxLengthReason,
            Metadata: null
        );

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Validate_WithCurrencyTooLong_ShouldHaveValidationError()
    {
        // Arrange
        var command = new CaptureTransactionCommand(
            TransactionId: Guid.NewGuid(),
            Amount: 500m,
            Currency: "TRYY", // 4 characters
            Reason: null,
            Metadata: null
        );

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldHaveValidationErrorFor(c => c.Currency)
            .WithErrorMessage("Currency must be a 3-letter ISO code.");
    }
}
