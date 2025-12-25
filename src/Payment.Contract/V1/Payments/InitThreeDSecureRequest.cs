namespace Payment.Contract.V1.Payments;

/// <summary>
/// Request to initialize 3D Secure payment flow
/// </summary>
public class InitThreeDSecureRequest
{
    /// <summary>
    /// Merchant's callback URL for 3DS result
    /// </summary>
    public string CallbackUrl { get; set; } = string.Empty;
    
    /// <summary>
    /// Merchant's cancel URL if user cancels 3DS
    /// </summary>
    public string? CancelUrl { get; set; }

    /// <summary>
    /// Card information for 3D Secure initialization (Required for NestPay)
    /// </summary>
    public CardInfo? Card { get; set; }
}
