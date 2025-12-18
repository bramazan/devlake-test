using Payment.Contract.Common;
using Payment.Domain.ValueObjects;

namespace Payment.Application.Interfaces;

/// <summary>
/// Service for Dynamic Currency Conversion (DCC) operations.
/// Handles DCC offer calculation, eligibility checks, and currency validation.
/// </summary>
public interface IDccService
{
    /// <summary>
    /// Calculates a DCC offer for the given transaction parameters.
    /// </summary>
    /// <param name="merchantAmount">Original transaction amount in merchant's currency</param>
    /// <param name="merchantCurrency">Merchant's currency code (ISO 4217)</param>
    /// <param name="cardholderCurrency">Cardholder's card currency code (ISO 4217)</param>
    /// <param name="merchantId">Merchant ID for retrieving DCC configuration</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>DCC offer with converted amount and markup details</returns>
    Task<Result<DccOffer>> CalculateDccOfferAsync(
        decimal merchantAmount,
        string merchantCurrency,
        string cardholderCurrency,
        Guid merchantId,
        CancellationToken ct = default
    );
    
    /// <summary>
    /// Checks if a transaction is eligible for DCC based on card currency, merchant currency, and merchant configuration.
    /// </summary>
    /// <param name="binNumber">Card BIN number for currency detection</param>
    /// <param name="merchantCurrency">Merchant's currency code</param>
    /// <param name="merchantId">Merchant ID for retrieving DCC configuration</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>True if DCC should be offered; false otherwise</returns>
    Task<Result<bool>> IsDccEligibleAsync(
        string binNumber,
        string merchantCurrency,
        Guid merchantId,
        CancellationToken ct = default
    );
}
