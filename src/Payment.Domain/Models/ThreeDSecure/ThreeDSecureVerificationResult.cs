namespace Payment.Domain.Models.ThreeDSecure;

/// <summary>
/// 3D Secure doğrulama sonucu
/// </summary>
public class ThreeDSecureVerificationResult
{
    public bool IsValid { get; set; }
    public bool IsAuthenticated { get; set; }
    public string MdStatus { get; set; }
    public string ErrorCode { get; set; }
    public string ErrorMessage { get; set; }
}
