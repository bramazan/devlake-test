using Payment.Domain.ValueObjects;

namespace Payment.Contract.V1.Payments;

public class RefundTransactionResponse
{
    public string RefundId { get; set; } = string.Empty;
    public string TransactionId { get; set; } = string.Empty;
    public Money Amount { get; set; } = null!;
    public string Status { get; set; } = string.Empty;  // REFUNDED, PARTIALLY_REFUNDED
    public decimal TotalRefunded { get; set; }
    public decimal RemainingAmount { get; set; }
    public DateTime? RefundedAt { get; set; }
    public string Message { get; set; } = string.Empty;
}
