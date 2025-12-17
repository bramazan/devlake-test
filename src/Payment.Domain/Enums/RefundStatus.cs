namespace Payment.Domain.Enums;

public enum RefundStatus
{
    Pending,    // DB: PENDING - Refund initiated
    Completed,  // DB: COMPLETED - Refund successful
    Failed      // DB: FAILED - Refund failed
}
