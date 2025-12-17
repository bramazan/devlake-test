namespace Payment.Contract.V1.Payments;

public class VoidTransactionRequest
{
    public string? Reason { get; set; }
    public Dictionary<string, string> Metadata { get; set; } = new();
}
