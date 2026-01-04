namespace Payment.Domain.Models;

/// <summary>
/// Request for voiding a transaction.
/// </summary>
public class VoidTransactionRequest
{
    public string TransactionId { get; set; } = string.Empty;
    public string? Reason { get; set; }
}

/// <summary>
/// Response from void operation.
/// </summary>
public class VoidTransactionResponse
{
    public bool Success { get; set; }
    public string? TransactionId { get; set; }
    public string? Status { get; set; }
    public string? Message { get; set; }
    public DateTime? VoidedAt { get; set; }
    public string? ErrorCode { get; set; }
    public string? ErrorMessage { get; set; }
}

/// <summary>
/// Request for refunding a transaction.
/// </summary>
public class RefundTransactionRequest
{
    public string TransactionId { get; set; } = string.Empty;
    public decimal? Amount { get; set; }
    public string? Currency { get; set; }
    public string? Reason { get; set; }
}

/// <summary>
/// Response from refund operation.
/// </summary>
public class RefundTransactionResponse
{
    public bool Success { get; set; }
    public string? TransactionId { get; set; }
    public string? RefundId { get; set; }
    public decimal? RefundedAmount { get; set; }
    public string? Status { get; set; }
    public string? Message { get; set; }
    public DateTime? RefundedAt { get; set; }
    public string? ErrorCode { get; set; }
    public string? ErrorMessage { get; set; }
}

/// <summary>
/// Request for capturing a pre-authorized transaction.
/// </summary>
public class CaptureTransactionRequest
{
    public string TransactionId { get; set; } = string.Empty;
    public decimal? Amount { get; set; }
    public string? Currency { get; set; }
}

/// <summary>
/// Response from capture operation.
/// </summary>
public class CaptureTransactionResponse
{
    public bool Success { get; set; }
    public string? TransactionId { get; set; }
    public string? CaptureId { get; set; }
    public decimal? CapturedAmount { get; set; }
    public string? Status { get; set; }
    public string? Message { get; set; }
    public DateTime? CapturedAt { get; set; }
    public string? ErrorCode { get; set; }
    public string? ErrorMessage { get; set; }
}
