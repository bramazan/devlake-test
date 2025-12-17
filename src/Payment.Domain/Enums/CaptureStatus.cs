namespace Payment.Domain.Enums;

public enum CaptureStatus
{
    Pending,    // DB: PENDING - Capture initiated
    Completed,  // DB: COMPLETED - Capture successful
    Failed      // DB: FAILED - Capture failed
}
