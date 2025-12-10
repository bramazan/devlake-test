using Payment.Domain.ValueObjects;

namespace Payment.Contract.V1.Payments;

public class RefundRequest
{
    public string TransactionId { get; set; } = string.Empty;
    public Money Amount { get; set; } = null!;
    public string? Reason { get; set; }
    public Dictionary<string, string> Metadata { get; set; } = new();
}