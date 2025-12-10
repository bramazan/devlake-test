namespace Payment.Contract.V1.Payments;

public class VoidRequest
{
    public string TransactionId { get; set; } = string.Empty;
    public string? Reason { get; set; }
    public Dictionary<string, string> Metadata { get; set; } = new();
}