using Payment.Domain.ValueObjects;

namespace Payment.Contract.V1.Payments;

public class RefundResponse
{
    public bool Success { get; set; }
    public string TransactionId { get; set; } = string.Empty;
    public string? RefundId { get; set; }
    public string? ConnectorRefundId { get; set; }
    public string? AuthCode { get; set; }
    public string? HostReference { get; set; }
    public string? Connector { get; set; }
    public Money? Amount { get; set; }
    public DateTime Timestamp { get; set; }
    public PaymentError? Error { get; set; }
}