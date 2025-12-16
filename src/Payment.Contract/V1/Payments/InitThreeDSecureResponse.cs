using System;

namespace Payment.Contract.V1.Payments;

/// <summary>
/// Response from 3D Secure initialization
/// </summary>
public class InitThreeDSecureResponse
{
    /// <summary>
    /// Whether the 3DS initialization was successful
    /// </summary>
    public bool Success { get; set; }
    
    /// <summary>
    /// Unique session ID for this 3DS flow
    /// </summary>
    public string ThreeDSessionId { get; set; } = string.Empty;
    
    /// <summary>
    /// Method to present 3DS to user: Redirect or Post
    /// </summary>
    public string Method { get; set; } = "Redirect";
    
    /// <summary>
    /// URL to redirect user to (when Method = Redirect)
    /// </summary>
    public string? RedirectUrl { get; set; }
    
    /// <summary>
    /// HTML content to render (when Method = Post)
    /// </summary>
    public string? HtmlContent { get; set; }
    
    /// <summary>
    /// When this 3DS session expires
    /// </summary>
    public DateTime ExpiresAt { get; set; }
    
    /// <summary>
    /// Error code if initialization failed
    /// </summary>
    public string? ErrorCode { get; set; }
    
    /// <summary>
    /// Error message if initialization failed
    /// </summary>
    public string? ErrorMessage { get; set; }
}
