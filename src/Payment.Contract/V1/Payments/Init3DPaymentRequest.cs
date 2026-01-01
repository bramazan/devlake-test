namespace Payment.Contract.V1.Payments;

/// <summary>
/// Request to initialize a transaction with 3D Secure flow
/// </summary>
public class Init3DPaymentRequest : PaymentContractRequest
{
    /// <summary>
    /// Merchant's callback URL for 3DS result.
    /// The bank will redirect the user to this URL after 3D authentication.
    /// </summary>
    public string CallbackUrl { get; set; } = string.Empty;

    /// <summary>
    /// Optional Cancel URL if the user cancels the 3D process at the bank page.
    /// </summary>
    public string? CancelUrl { get; set; }
}
