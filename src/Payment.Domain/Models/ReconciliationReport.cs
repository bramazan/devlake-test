namespace Payment.Domain.Models;

/// <summary>
/// Result of a reconciliation run between payment database and ledger.
/// </summary>
public class ReconciliationReport
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }
    public DateTime ExecutedAt { get; set; } = DateTime.UtcNow;
    public TimeSpan Duration { get; set; }
    
    // Summary counts
    public int TotalDbTransactions { get; set; }
    public int TotalLedgerTransactions { get; set; }
    public int MatchedCount { get; set; }
    public int MismatchCount { get; set; }
    public int OrphanDbCount { get; set; }
    public int OrphanLedgerCount { get; set; }
    public int PendingSyncCount { get; set; }
    
    // Discrepancy details
    public List<ReconciliationDiscrepancy> Discrepancies { get; set; } = new();
    
    // Computed properties
    public decimal MatchRate => TotalDbTransactions > 0 
        ? (decimal)MatchedCount / TotalDbTransactions * 100 
        : 100;
    
    public bool IsSuccessful => MismatchCount == 0 && OrphanDbCount == 0 && OrphanLedgerCount == 0;
}
