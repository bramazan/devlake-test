using Payment.Domain.ValueObjects;

namespace Payment.Contract.V1.Payments;

public class PaymentResponse
{
    public bool Success { get; set; }
    public string TransactionId { get; set; } = string.Empty;
    public string? PaymentId { get; set; }
    public string? ConnectorPaymentId { get; set; }
    public string? AuthCode { get; set; }
    public string? HostReference { get; set; }
    public string? Connector { get; set; }
    public Money? Amount { get; set; }
    public int Installment { get; set; }
    public CardResponseInfo? Card { get; set; }
    public DateTime Timestamp { get; set; }
    public PaymentError? Error { get; set; }
}

public class CardResponseInfo
{
    public string? MaskedNumber { get; set; }
    public string? Type { get; set; }
    public string? Association { get; set; }
    public string? Brand { get; set; }
}

public class PaymentError
{
    public string Code { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string? ConnectorCode { get; set; }
    public string? ConnectorMessage { get; set; }
    public Dictionary<string, object>? Details { get; set; }
    public string? TraceId { get; set; }
}