using Payment.Domain.ValueObjects;

namespace Payment.Contract.V1.Payments;

public class PaymentResponse
{
    public bool IsSuccess { get; set; }
    public string TransactionId { get; set; } = string.Empty;
    
    /// <summary>
    /// Merchant's own reference ID (echoed back for correlation).
    /// </summary>
    public string? ExternalId { get; set; }
    
    public string? PaymentId { get; set; }
    public string? ConnectorPaymentId { get; set; }
    public string? AuthCode { get; set; }
    public string? HostReference { get; set; }
    public string? Connector { get; set; }
    public Money? Amount { get; set; }
    public int Installment { get; set; }
    public CardResponseInfo? Card { get; set; }
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    public PaymentError? Error { get; set; }
}

public class CardResponseInfo
{
    public string? MaskedNumber { get; set; }
    public string? Type { get; set; }
    public string? Association { get; set; }
    public string? Brand { get; set; }
    public string? BinNumber { get; set; }
    public string? LastFourDigits { get; set; }
}

/// <summary>
/// Standardized error response for payment operations.
/// </summary>
public class PaymentError
{
    /// <summary>
    /// Internal error code (e.g., PAYMENT_DECLINED, CARD_EXPIRED).
    /// </summary>
    public string Code { get; set; } = string.Empty;
    
    /// <summary>
    /// Human-readable error message.
    /// </summary>
    public string Message { get; set; } = string.Empty;
    
    /// <summary>
    /// Error category for client-side handling.
    /// Values: CARD_ERROR, VALIDATION_ERROR, FRAUD_ERROR, SYSTEM_ERROR, CONNECTOR_ERROR
    /// </summary>
    public string? ErrorGroup { get; set; }
    
    /// <summary>
    /// Original error code from bank/connector.
    /// </summary>
    public string? ConnectorCode { get; set; }
    
    /// <summary>
    /// Original error message from bank/connector.
    /// </summary>
    public string? ConnectorMessage { get; set; }
}

