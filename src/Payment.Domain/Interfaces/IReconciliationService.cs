using Payment.Domain.Common;
using Payment.Domain.Models;

namespace Payment.Domain.Interfaces;

/// <summary>
/// Service for reconciling payment transactions with ledger entries.
/// </summary>
public interface IReconciliationService
{
    /// <summary>
    /// Runs reconciliation for the specified date range.
    /// </summary>
    /// <param name="startDate">Start date (inclusive)</param>
    /// <param name="endDate">End date (inclusive)</param>
    /// <param name="merchantId">Optional filter by merchant</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Reconciliation report with matches and discrepancies</returns>
    Task<Result<ReconciliationReport>> RunReconciliationAsync(
        DateOnly startDate,
        DateOnly endDate,
        Guid? merchantId = null,
        CancellationToken cancellationToken = default);
}
