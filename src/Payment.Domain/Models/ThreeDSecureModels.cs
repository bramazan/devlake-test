namespace Payment.Domain.Models;

/// <summary>
/// Request for initializing 3D Secure payment flow.
/// Used by IThreeDSecureService.InitializeAsync
/// </summary>
public class InitThreeDSecureRequest
{
    /// <summary>Transaction ID to initialize 3DS for</summary>
    public string TransactionId { get; set; } = string.Empty;
    
    /// <summary>Callback URL for 3DS gateway (absolute URL recommended)</summary>
    public string? CallbackUrl { get; set; }
    
    /// <summary>Cancel/failure URL for 3DS gateway</summary>
    public string? CancelUrl { get; set; }
    
    /// <summary>Card information for 3DS initialization</summary>
    public CardInfo? Card { get; set; }
}

/// <summary>
/// Response from 3D Secure initialization.
/// </summary>
public class InitThreeDSecureResponse
{
    public bool Success { get; set; }
    public string? ThreeDSessionId { get; set; }
    public ThreeDSecure.ThreeDSecureMethod Method { get; set; }
    public string? RedirectUrl { get; set; }
    public string? HtmlContent { get; set; }
    public DateTime? ExpiresAt { get; set; }
    public string? ErrorCode { get; set; }
    public string? ErrorMessage { get; set; }
}

/// <summary>
/// Request for initializing a new 3D payment (creates transaction + initiates 3DS).
/// Used by IThreeDSecureService.Init3DPaymentAsync
/// </summary>
public class Init3DPaymentRequest
{
    public string MerchantId { get; set; } = string.Empty;
    public Domain.ValueObjects.Money Amount { get; set; } = null!;
    public int? Installment { get; set; }
    public CardInfo? Card { get; set; }
    public BuyerInfo? Buyer { get; set; }
    public Guid? BuyerId { get; set; }
    public AddressInfo? BillingAddress { get; set; }
    public AddressInfo? ShippingAddress { get; set; }
    public string? ExternalId { get; set; }
    public string? BasketId { get; set; }
    public string? Description { get; set; }
    public IList<BasketItemInfo>? BasketItems { get; set; }
    public Dictionary<string, string>? Metadata { get; set; }
    public string? CallbackUrl { get; set; }
    public string? CancelUrl { get; set; }
}

/// <summary>
/// Request for completing or processing callback of 3D Secure transaction.
/// Used by IThreeDSecureService.ProcessCallbackAsync and CompleteAsync
/// </summary>
public class Complete3DSecureRequest
{
    public string? TransactionId { get; set; }
    public string? SessionId { get; set; }
    
    // 3DS callback parameters
    public string? MdStatus { get; set; }
    public string? Cavv { get; set; }
    public string? Eci { get; set; }
    public string? Xid { get; set; }
    public string? Md { get; set; } // Added Md property (Nestpay token)
    public string? Hash { get; set; }
    
    // Optional card info for completion step (if connector requires it)
    public CardInfo? Card { get; set; }
}

/// <summary>
/// Response from 3D Secure completion or callback processing.
/// </summary>
public class Complete3DSecureResponse
{
    public bool Success { get; set; }
    public string? TransactionId { get; set; }
    public string? Status { get; set; }
    public string? Message { get; set; }
    public string? ProvisionCode { get; set; }
    public DateTime? CompletedAt { get; set; }
    public string? ErrorCode { get; set; }
    public string? ErrorMessage { get; set; }
}
