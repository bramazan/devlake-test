using Payment.Domain.Common;
using Payment.Domain.Enums;

namespace Payment.Domain.Entities;

public class Dispute : BaseEntity
{
    public Guid TransactionId { get; set; }
    public Transaction Transaction { get; set; } = null!;
    
    public decimal Amount { get; set; }
    public string Currency { get; set; } = "TRY";
    public string Reason { get; set; } = string.Empty;
    
    public DisputeStatus Status { get; set; }
    public DateTime? ReplyBy { get; set; }
    
    public string? EvidenceFilePath { get; set; }
    public DateTime? EvidenceSubmittedAt { get; set; }
}
