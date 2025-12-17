using Payment.Domain.ValueObjects;

namespace Payment.Contract.V1.Payments;

public class RefundTransactionRequest
{
    public Money? Amount { get; set; }  // Null = Full refund
    public string? Reason { get; set; }
    public Dictionary<string, string> Metadata { get; set; } = new();
}
