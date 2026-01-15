namespace Payment.Contract.V1.Payments;

public class RefundTransactionRequest
{
    /// <summary>
    /// Refund amount. If null, full refund will be performed.
    /// </summary>
    public decimal? Amount { get; set; }
    
    /// <summary>
    /// Currency code (e.g., TRY, USD, EUR). Required if amount is specified.
    /// </summary>
    public string? Currency { get; set; }
    
    /// <summary>
    /// Reason for the refund.
    /// </summary>
    public string? Reason { get; set; }
    
    /// <summary>
    /// Additional metadata for the refund operation.
    /// </summary>
    public Dictionary<string, string>? Metadata { get; set; }
}
