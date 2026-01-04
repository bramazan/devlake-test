using Payment.Domain.Entities;

namespace Payment.Domain.Interfaces;

/// <summary>
/// Service for currency-related operations.
/// Provides currency code conversions and validation using database-backed data.
/// </summary>
public interface ICurrencyService
{
    /// <summary>
    /// Converts ISO 4217 alpha code to numeric code.
    /// </summary>
    /// <param name="alphaCode">Alpha currency code (e.g., "TRY", "USD", "EUR")</param>
    /// <returns>Numeric currency code (e.g., "949", "840", "978") or null if not found</returns>
    string? GetNumericCode(string alphaCode);

    /// <summary>
    /// Converts numeric code to ISO 4217 alpha code.
    /// </summary>
    /// <param name="numericCode">Numeric currency code (e.g., "949", "840", "978")</param>
    /// <returns>Alpha currency code (e.g., "TRY", "USD", "EUR") or null if not found</returns>
    string? GetAlphaCode(string numericCode);

    /// <summary>
    /// Checks if a currency is supported and active.
    /// </summary>
    /// <param name="alphaCode">Alpha currency code to check</param>
    /// <returns>True if the currency is supported and active</returns>
    bool IsSupported(string alphaCode);

    /// <summary>
    /// Gets currency details by alpha code.
    /// </summary>
    /// <param name="alphaCode">Alpha currency code</param>
    /// <returns>Currency entity or null if not found</returns>
    Currency? GetCurrency(string alphaCode);

    /// <summary>
    /// Gets all active currencies.
    /// </summary>
    /// <returns>Collection of active currencies</returns>
    IReadOnlyCollection<Currency> GetActiveCurrencies();
}
