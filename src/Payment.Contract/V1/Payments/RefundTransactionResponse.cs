namespace Payment.Contract.V1.Payments;

public class RefundTransactionResponse
{
    public string TransactionId { get; set; } = string.Empty;
    public string? RefundId { get; set; }
    public decimal RefundedAmount { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime? RefundedAt { get; set; }
    public string Message { get; set; } = string.Empty;
}
