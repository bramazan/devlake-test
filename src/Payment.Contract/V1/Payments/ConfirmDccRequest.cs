namespace Payment.Contract.V1.Payments;

/// <summary>
/// Request to confirm or reject a DCC (Dynamic Currency Conversion) offer.
/// </summary>
public record ConfirmDccRequest
{
    /// <summary>
    /// True to accept the DCC offer (pay in cardholder's currency),
    /// False to reject it (pay in merchant's currency).
    /// </summary>
    public bool AcceptDcc { get; init; }
}
