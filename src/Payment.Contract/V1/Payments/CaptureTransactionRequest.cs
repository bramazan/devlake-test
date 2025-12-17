using Payment.Domain.ValueObjects;

namespace Payment.Contract.V1.Payments;

public class CaptureTransactionRequest
{
    public Money? Amount { get; set; }  // Null = Full capture
    public string? Reason { get; set; }
    public Dictionary<string, string>? Metadata { get; set; }
}
