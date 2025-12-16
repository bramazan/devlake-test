using System;

namespace Payment.Contract.V1.Payments;

/// <summary>
/// Result of 3D Secure callback processing
/// </summary>
public class ThreeDSecureCallbackResult
{
    public bool Success { get; set; }
    public string TransactionId { get; set; } = string.Empty;
    public string? ErrorCode { get; set; }
    public string? ErrorMessage { get; set; }
    public string RedirectUrl { get; set; } = string.Empty;
}
