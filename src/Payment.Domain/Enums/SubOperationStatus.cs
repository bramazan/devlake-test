namespace Payment.Domain.Enums;

/// <summary>
/// Status for sub-operations like Refund and Capture.
/// Replaces individual RefundStatus and CaptureStatus enums.
/// </summary>
public enum SubOperationStatus
{
    /// <summary>Operation is pending/processing</summary>
    Pending = 0,
    
    /// <summary>Operation completed successfully</summary>
    Success = 1,
    
    /// <summary>Operation failed</summary>
    Failed = 2
}
