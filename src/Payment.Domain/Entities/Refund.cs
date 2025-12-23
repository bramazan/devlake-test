using Payment.Domain.Common;
using Payment.Domain.Enums;

namespace Payment.Domain.Entities;

/// <summary>
/// Refund operations. Supports partial refunds.
/// </summary>
public class Refund : BaseEntity
{
    public Guid TransactionId { get; private set; }
    
    public decimal Amount { get; private set; }
    public string? Reason { get; private set; }
    public SubOperationStatus Status { get; private set; }
    public string? ProviderRefundId { get; private set; }
    
    public string? ErrorCode { get; private set; }
    public string? ErrorMessage { get; private set; }
    
    // Navigation
    public Transaction Transaction { get; private set; } = null!;
    
    private Refund() { } // EF Core
    
    public Refund(Guid transactionId, decimal amount, string? reason = null)
    {
        TransactionId = transactionId;
        Amount = amount;
        Reason = reason;
        Status = SubOperationStatus.Pending;
    }
    
    public void MarkAsCompleted(string? providerRefundId)
    {
        if (Status != SubOperationStatus.Pending)
            throw new InvalidOperationException($"Cannot complete refund in status {Status}");
        
        Status = SubOperationStatus.Success;
        ProviderRefundId = providerRefundId;
        UpdatedAt = DateTime.UtcNow;
    }
    
    public void MarkAsFailed(string errorCode, string errorMessage)
    {
        if (Status != SubOperationStatus.Pending)
            throw new InvalidOperationException($"Cannot fail refund in status {Status}");
        
        Status = SubOperationStatus.Failed;
        ErrorCode = errorCode;
        ErrorMessage = errorMessage;
        UpdatedAt = DateTime.UtcNow;
    }
}
