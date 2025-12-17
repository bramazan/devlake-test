namespace Payment.Domain.Enums;

public enum TransactionStatus
{
    Created,            // DB: CREATED
    Processing,         // DB: PROCESSING
    ThreeDInitiated,    // DB: THREE_D_INITIATED - 3DS flow started
    ThreeDPending,      // DB: THREE_D_PENDING - Waiting for 3DS callback
    ThreeDCompleted,    // DB: THREE_D_COMPLETED - 3DS verification successful
    ThreeDFailed,       // DB: THREE_D_FAILED - 3DS verification failed
    Authorized,         // DB: AUTHORIZED
    PartiallyCaptured,  // DB: PARTIALLY_CAPTURED - Pre-auth partially captured
    Completed,          // DB: COMPLETED
    Failed,             // DB: FAILED
    Refunded,           // DB: REFUNDED
    PartiallyRefunded,  // DB: PARTIALLY_REFUNDED
    Voided,             // DB: VOIDED - Void/Cancel edilmiş
    Canceled            // DB: CANCELED
}
