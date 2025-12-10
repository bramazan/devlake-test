namespace Payment.Contract.V1.Payments;

public class VoidResponse
{
    public bool Success { get; set; }
    public string TransactionId { get; set; } = string.Empty;
    public string? VoidId { get; set; }
    public string? ConnectorVoidId { get; set; }
    public string? AuthCode { get; set; }
    public string? HostReference { get; set; }
    public string? Connector { get; set; }
    public DateTime Timestamp { get; set; }
    public PaymentError? Error { get; set; }
}