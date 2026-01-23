using Payment.Domain.ValueObjects;

namespace Payment.Domain.Models;

public class PaymentRequest
{
    public string TransactionId { get; set; } = string.Empty;
    public string MerchantId { get; set; } = string.Empty;
    public Money Amount { get; set; } = null!;
    public int Installment { get; set; } = 1;
    public CardInfo Card { get; set; } = null!;
    public BuyerInfo? Buyer { get; set; }
    public List<BasketItemInfo>? BasketItems { get; set; }
    public AddressInfo? BillingAddress { get; set; }
    public AddressInfo? ShippingAddress { get; set; }
    public string? ExternalId { get; set; }
    public string? BasketId { get; set; }
    public string? Description { get; set; }
    public Dictionary<string, string> Metadata { get; set; } = new();
}

public class PaymentResponse
{
    public bool IsSuccess { get; set; }
    public string TransactionId { get; set; } = string.Empty;
    public string? PaymentId { get; set; }
    public string? ConnectorPaymentId { get; set; }
    public string? AuthCode { get; set; }
    public string? HostReference { get; set; }
    public string? ProvisionCode { get; set; }
    public string? Connector { get; set; }
    public Money? Amount { get; set; }
    public int Installment { get; set; }
    public CardInfo? Card { get; set; }
    public DateTime Timestamp { get; set; }
    public PaymentError? Error { get; set; }
    
    /// <summary>Raw response from connector for debugging/compliance</summary>
    public string? RawResponse { get; set; }
}

public class PaymentError
{
    public string Code { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public string? ConnectorCode { get; set; }
    public string? ConnectorMessage { get; set; }
}

public class BasketItemInfo
{
    public string? Id { get; set; }
    public string? Name { get; set; }
    public int Quantity { get; set; }
    public Money? Price { get; set; }
}

public class AddressInfo
{
    public string? ContactName { get; set; }
    public string? City { get; set; }
    public string? Country { get; set; }
    public string? Address { get; set; }
    public string? PostalCode { get; set; }
}

public class RefundRequest
{
    public string TransactionId { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string Currency { get; set; } = string.Empty;
    public string? Reason { get; set; }
}

public class RefundResponse
{
    public bool Success { get; set; }
    public string TransactionId { get; set; } = string.Empty;
    public string? ConnectorRefundId { get; set; }
    public PaymentError? Error { get; set; }
}

public class CaptureRequest
{
    public string ProviderTransactionId { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string Currency { get; set; } = string.Empty;
    public string? Reason { get; set; }
}

public class CaptureResponse
{
    public bool Success { get; set; }
    public string? ConnectorCaptureId { get; set; }
    public decimal CapturedAmount { get; set; }
    public PaymentError? Error { get; set; }
}

public class VoidRequest
{
    public string TransactionId { get; set; } = string.Empty;
}

public class VoidResponse
{
    public bool IsSuccess { get; set; }
    public string TransactionId { get; set; } = string.Empty;
    public string ErrorMessage { get; set; } = string.Empty;
}

/// <summary>
/// İşlem sorgulama isteği - OrderInquiry
/// </summary>
public class QueryRequest
{
    public string TransactionId { get; set; } = string.Empty;
    public string? OrderId { get; set; }
}

/// <summary>
/// İşlem sorgulama yanıtı
/// </summary>
public class QueryResponse
{
    public bool IsSuccess { get; set; }
    public string TransactionId { get; set; } = string.Empty;
    public string? OrderId { get; set; }
    public string? TransId { get; set; }
    public string? AuthCode { get; set; }
    public string? HostReference { get; set; }
    public string? Status { get; set; } // Approved, Declined, Error
    public string? ProcReturnCode { get; set; }
    public DateTime? TransactionDate { get; set; }
    public decimal? Amount { get; set; }
    public string? Currency { get; set; }
    public PaymentError? Error { get; set; }
    
    // Zenginleştirilmiş alanlar - Banka sorgulama yanıtlarından
    
    /// <summary>İşlem durumu: D(Declined), A(Auth), C(Capture), PN(Pending), CNCL(Cancelled), ERR(Error), S(Sale), R(Reversal), V(Void)</summary>
    public string? TransactionStatus { get; set; }
    
    /// <summary>İşlem tipi: S(Sale), C(Credit/Refund)</summary>
    public string? ChargeType { get; set; }
    
    /// <summary>Orijinal/Ön otorizasyon tutarı</summary>
    public decimal? OriginalAmount { get; set; }
    
    /// <summary>Kapama tutarı</summary>
    public decimal? CapturedAmount { get; set; }
    
    /// <summary>Otorizasyon tarihi</summary>
    public DateTime? AuthorizationDate { get; set; }
    
    /// <summary>Kapama tarihi</summary>
    public DateTime? CaptureDate { get; set; }
    
    /// <summary>Gün sonu numarası</summary>
    public string? SettlementId { get; set; }
}

