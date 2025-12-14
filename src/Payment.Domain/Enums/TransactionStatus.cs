namespace Payment.Domain.Enums;

public enum TransactionStatus
{
    Created,            // DB: CREATED
    Processing,         // DB: PROCESSING
    Authorized,         // DB: AUTHORIZED
    Completed,          // DB: COMPLETED
    Failed,             // DB: FAILED
    Refunded,           // DB: REFUNDED
    PartiallyRefunded,  // DB: PARTIALLY_REFUNDED
    Canceled            // DB: CANCELED
}
