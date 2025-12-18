namespace Payment.Domain.Enums;

/// <summary>
/// Status of a reconciliation comparison result.
/// </summary>
public enum ReconciliationStatus
{
    /// <summary>Transaction and ledger entry match perfectly</summary>
    MATCHED,
    
    /// <summary>Amount differs between DB and Ledger</summary>
    AMOUNT_MISMATCH,
    
    /// <summary>Transaction exists in DB but not in Ledger</summary>
    ORPHAN_DB,
    
    /// <summary>Entry exists in Ledger but not in DB</summary>
    ORPHAN_LEDGER,
    
    /// <summary>Transaction pending ledger sync (no LedgerTransactionId yet)</summary>
    PENDING_SYNC
}
