namespace Payment.Domain.Models.ThreeDSecure;

/// <summary>
/// 3D Secure başlatma yanıtı
/// </summary>
public class ThreeDSecureInitResponse
{
    public bool Success { get; set; }
    public string ThreeDSessionId { get; set; }
    public string RedirectUrl { get; set; }
    public string HtmlContent { get; set; }  // POST form için
    public ThreeDSecureMethod Method { get; set; }  // Redirect veya Post
    public string ErrorCode { get; set; }
    public string ErrorMessage { get; set; }
}

public enum ThreeDSecureMethod
{
    Redirect,  // URL'e yönlendirme
    Post,      // HTML form POST
    Html       // Raw HTML content
}
