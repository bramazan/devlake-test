using System.Collections.Generic;

namespace Payment.Domain.Models.ThreeDSecure;

/// <summary>
/// 3D Secure tamamlama isteği
/// </summary>
public class ThreeDSecureCompleteRequest
{
    public string ThreeDSessionId { get; set; }
    public string TransactionId { get; set; }
    public Dictionary<string, string> CallbackParameters { get; set; }
    public CardInfo Card { get; set; }
    public decimal Amount { get; set; }
    public string Currency { get; set; }
}
