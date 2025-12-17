using Payment.Domain.Common;
using Payment.Domain.Enums;

namespace Payment.Domain.Entities;

public class Capture : BaseEntity
{
    public Guid TransactionId { get; private set; }
    public decimal Amount { get; private set; }
    public string Currency { get; private set; } = string.Empty;
    public CaptureStatus Status { get; private set; }
    public string? ProviderCaptureId { get; private set; }
    public string? Reason { get; private set; }
    public string? ErrorCode { get; private set; }
    public string? ErrorMessage { get; private set; }
    public DateTime? CompletedAt { get; private set; }
    
    // Navigation property
    public Transaction Transaction { get; private set; } = null!;

    // Private constructor for EF Core
    private Capture() { }

    public Capture(
        Guid transactionId,
        decimal amount,
        string currency,
        string? reason)
    {
        TransactionId = transactionId;
        Amount = amount;
        Currency = currency;
        Reason = reason;
        Status = CaptureStatus.Pending;
    }

    public void MarkAsCompleted(string? providerCaptureId)
    {
        if (Status != CaptureStatus.Pending)
            throw new InvalidOperationException(
                $"Cannot complete capture in status {Status}");

        Status = CaptureStatus.Completed;
        ProviderCaptureId = providerCaptureId;
        CompletedAt = DateTime.UtcNow;
    }

    public void MarkAsFailed(string errorCode, string errorMessage)
    {
        if (Status != CaptureStatus.Pending)
            throw new InvalidOperationException(
                $"Cannot mark capture as failed in status {Status}");

        Status = CaptureStatus.Failed;
        ErrorCode = errorCode;
        ErrorMessage = errorMessage;
    }
}
