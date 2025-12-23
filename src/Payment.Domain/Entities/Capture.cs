using Payment.Domain.Common;
using Payment.Domain.Enums;

namespace Payment.Domain.Entities;

/// <summary>
/// For PRE_AUTH/POST_AUTH operations (hotel, rental scenarios).
/// </summary>
public class Capture : BaseEntity
{
    public Guid TransactionId { get; private set; }
    
    public decimal Amount { get; private set; }
    public SubOperationStatus Status { get; private set; }
    public string? ProviderCaptureId { get; private set; }
    
    public DateTime? CompletedAt { get; private set; }
    
    // Navigation property
    public Transaction Transaction { get; private set; } = null!;

    private Capture() { } // For EF Core

    public Capture(Guid transactionId, decimal amount)
    {
        TransactionId = transactionId;
        Amount = amount;
        Status = SubOperationStatus.Pending;
    }

    public void MarkAsCompleted(string? providerCaptureId)
    {
        if (Status != SubOperationStatus.Pending)
            throw new InvalidOperationException($"Cannot complete capture in status {Status}");

        Status = SubOperationStatus.Success;
        ProviderCaptureId = providerCaptureId;
        CompletedAt = DateTime.UtcNow;
    }

    public void MarkAsFailed()
    {
        if (Status != SubOperationStatus.Pending)
            throw new InvalidOperationException($"Cannot mark capture as failed in status {Status}");

        Status = SubOperationStatus.Failed;
    }
}
