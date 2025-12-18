namespace Payment.Infrastructure.Services.Reconciliation;

/// <summary>
/// Configuration options for reconciliation.
/// </summary>
public class ReconciliationOptions
{
    public const string SectionName = "Reconciliation";
    
    /// <summary>
    /// Cron schedule for the reconciliation job (default: 3 AM daily).
    /// </summary>
    public string Schedule { get; set; } = "0 3 * * *";
    
    /// <summary>
    /// Default number of days to look back for reconciliation.
    /// </summary>
    public int DefaultLookbackDays { get; set; } = 1;
    
    /// <summary>
    /// Batch size for fetching transactions.
    /// </summary>
    public int BatchSize { get; set; } = 1000;
    
    /// <summary>
    /// Maximum concurrent merchant reconciliations.
    /// </summary>
    public int MaxConcurrentMerchants { get; set; } = 4;
    
    /// <summary>
    /// Timeout in minutes for reconciliation job.
    /// </summary>
    public int TimeoutMinutes { get; set; } = 30;
    
    /// <summary>
    /// Ledger name to use for queries.
    /// </summary>
    public string LedgerName { get; set; } = "odeal";
    
    /// <summary>
    /// Whether the scheduled job is enabled.
    /// </summary>
    public bool Enabled { get; set; } = true;
}
