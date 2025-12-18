namespace Payment.Domain.Models;

/// <summary>
/// Summary of a ledger transaction from Formance for reconciliation purposes.
/// </summary>
public record LedgerTransactionSummary(
    string TxId,
    long AmountInCents,
    string Asset,
    Dictionary<string, string> Metadata,
    DateTime Timestamp)
{
    /// <summary>
    /// Gets the transaction ID from metadata if present.
    /// </summary>
    public Guid? GetPaymentTransactionId()
    {
        if (Metadata.TryGetValue("transaction_id", out var txId) && 
            Guid.TryParse(txId, out var guid))
        {
            return guid;
        }
        return null;
    }
    
    /// <summary>
    /// Gets the amount as decimal.
    /// </summary>
    public decimal Amount => AmountInCents / 100m;
}
