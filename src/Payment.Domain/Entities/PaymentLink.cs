using Payment.Domain.Common;
using Payment.Domain.Enums;

namespace Payment.Domain.Entities;

public class PaymentLink : BaseEntity
{
    public Guid MerchantId { get; set; }
    public string LinkToken { get; set; } = default!;
    public decimal Amount { get; set; }
    public string Currency { get; set; } = "TRY";
    public string Description { get; set; } = default!;
    public DateTime? ExpiryDate { get; set; }
    public PaymentLinkStatus Status { get; set; }
    
    // Optional: Reference number for merchant side
    public string? ReferenceNumber { get; set; }
    public bool InstallmentEnabled { get; set; }
    
    // To protect against editing used links
    public DateTime? PaidAt { get; set; }
}
