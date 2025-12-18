using Payment.Domain.Common;
using Payment.Domain.Models;

namespace Payment.Domain.Interfaces;

public interface ILedgerClient
{
    Task<Result<string>> CreateTransactionAsync(string ledgerName, object transaction);
    Task<Result<bool>> CheckHealthAsync();
    
    /// <summary>
    /// Gets ledger transactions for a date range (for reconciliation).
    /// </summary>
    Task<Result<List<LedgerTransactionSummary>>> GetTransactionsAsync(
        string ledgerName,
        DateOnly from,
        DateOnly to,
        int pageSize = 100,
        string? cursor = null);
}

