using Payment.Contract.Common;
using Payment.Domain.Entities;

namespace Payment.Application.Interfaces;

/// <summary>
/// Centralized service for connector configuration selection and routing.
/// Solves N+1 query problem by fetching connector configs with all related data in a single query.
/// </summary>
public interface IConnectorSelectionService
{
    /// <summary>
    /// Selects appropriate connector configuration based on routing strategy.
    /// Fetches ConnectorConfiguration with Connector and Bank in a single query (no N+1).
    /// </summary>
    /// <param name="binNumber">Card BIN number (first 6 digits)</param>
    /// <param name="amount">Transaction amount</param>
    /// <param name="currency">Transaction currency</param>
    /// <param name="merchantId">Merchant ID</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>Result containing selected ConnectorConfiguration with all relations loaded</returns>
    Task<Result<ConnectorConfiguration>> SelectConnectorConfigAsync(
        string binNumber,
        decimal amount,
        string currency,
        string merchantId,
        CancellationToken ct = default);
}
