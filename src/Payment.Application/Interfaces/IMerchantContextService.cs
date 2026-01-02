using Payment.Contract.Common;
using Payment.Domain.Entities;

namespace Payment.Application.Interfaces;

/// <summary>
/// Centralized service for merchant validation and retrieval.
/// Ensures merchant is fetched once per request and validated consistently.
/// </summary>
public interface IMerchantContextService
{
    /// <summary>
    /// Gets and validates a merchant by ID.
    /// </summary>
    /// <param name="merchantId">Merchant ID as string (GUID format)</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>Result containing validated Merchant entity or error</returns>
    Task<Result<Merchant>> GetAndValidateMerchantAsync(string merchantId, CancellationToken ct = default);
}
