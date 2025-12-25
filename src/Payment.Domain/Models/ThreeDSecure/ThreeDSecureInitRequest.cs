using System.Collections.Generic;

namespace Payment.Domain.Models.ThreeDSecure;

/// <summary>
/// 3D Secure başlatma isteği
/// </summary>
public class ThreeDSecureInitRequest
{
    public decimal Amount { get; set; }
    public string Currency { get; set; }
    public int InstallmentCount { get; set; }
    public CardInfo? Card { get; set; }
    public string CallbackUrl { get; set; }
    public string CancelUrl { get; set; }
    public string OrderId { get; set; } = string.Empty;
    public BuyerInfo Buyer { get; set; }
}
