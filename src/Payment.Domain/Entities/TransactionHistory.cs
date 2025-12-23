using Payment.Domain.Common;
using Payment.Domain.Enums;

namespace Payment.Domain.Entities;

/// <summary>
/// Audit trail for transaction status changes.
/// </summary>
public class TransactionHistory : BaseEntity
{
    public Guid TransactionId { get; private set; }
    
    public TransactionStatus? PreviousStatus { get; private set; }
    public TransactionStatus NewStatus { get; private set; }
    public string? Message { get; private set; }
    
    // Navigation
    public Transaction Transaction { get; private set; } = null!;
    
    private TransactionHistory() { } // For EF Core
    
    public TransactionHistory(
        Guid transactionId,
        TransactionStatus newStatus,
        TransactionStatus? previousStatus = null,
        string? message = null)
    {
        TransactionId = transactionId;
        NewStatus = newStatus;
        PreviousStatus = previousStatus;
        Message = message;
    }
    
    public static TransactionHistory Create(
        Guid transactionId,
        TransactionStatus newStatus,
        TransactionStatus? previousStatus = null,
        string? message = null)
    {
        return new TransactionHistory(transactionId, newStatus, previousStatus, message);
    }
}
