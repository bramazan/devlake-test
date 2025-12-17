namespace Payment.Contract.V1.Payments;

public class VoidTransactionResponse
{
    public string TransactionId { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public DateTime? VoidedAt { get; set; }
    public string Message { get; set; } = string.Empty;
}
