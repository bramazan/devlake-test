using Payment.Domain.Common;
using Payment.Domain.Entities;

namespace Payment.Domain.Interfaces;

/// <summary>
/// Service for calculating settlements for merchants.
/// </summary>
public interface ISettlementService
{
    /// <summary>
    /// Calculates settlements for all merchants for the specified date range.
    /// </summary>
    /// <param name="startDate">Start date (inclusive)</param>
    /// <param name="endDate">End date (inclusive)</param>
    /// <param name="merchantId">Optional filter by merchant</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>List of calculated settlements</returns>
    Task<Result<List<Settlement>>> CalculateSettlementsAsync(
        DateOnly startDate,
        DateOnly endDate,
        Guid? merchantId = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets a settlement by ID with its items.
    /// </summary>
    /// <param name="settlementId">Settlement ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Settlement with items</returns>
    Task<Result<Settlement>> GetSettlementAsync(
        Guid settlementId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets settlements for a merchant within a date range.
    /// </summary>
    /// <param name="merchantId">Merchant ID</param>
    /// <param name="startDate">Start date filter</param>
    /// <param name="endDate">End date filter</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>List of settlements</returns>
    Task<Result<List<Settlement>>> GetSettlementsByMerchantAsync(
        Guid merchantId,
        DateOnly? startDate = null,
        DateOnly? endDate = null,
        CancellationToken cancellationToken = default);
}
