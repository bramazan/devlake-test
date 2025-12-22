namespace Payment.Domain.Enums;

/// <summary>
/// Transaction lifecycle status.
/// Note: 3D Secure states are now tracked in TransactionDetails.
/// Partial states (PartiallyCaptured, PartiallyRefunded) are calculated at runtime.
/// </summary>
public enum TransactionStatus
{
    Created = 0,        // DB: CREATED
    Processing = 1,     // DB: PROCESSING
    Authorized = 2,     // DB: AUTHORIZED
    Completed = 3,      // DB: COMPLETED
    Failed = 4,         // DB: FAILED
    Refunded = 5,       // DB: REFUNDED
    Canceled = 6        // DB: CANCELED (includes former Voided)
}
