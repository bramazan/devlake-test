namespace Payment.Contract.V1.Payments;

/// <summary>
/// Response for 3DS Complete operation
/// </summary>
public class Complete3DSecureResponse
{
    public Guid TransactionId { get; set; }
    public string Status { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public string? ProvisionCode { get; set; }
    public DateTime CompletedAt { get; set; }
}
