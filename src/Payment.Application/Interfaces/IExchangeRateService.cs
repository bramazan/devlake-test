using Payment.Contract.Common;

namespace Payment.Application.Interfaces;

public interface IExchangeRateService
{
    /// <summary>
    /// Gets the current exchange rate from source to target currency.
    /// </summary>
    Task<Result<decimal>> GetExchangeRateAsync(string fromCurrency, string toCurrency, CancellationToken ct = default);

    /// <summary>
    /// Converts an amount from source to target currency.
    /// </summary>
    Task<Result<decimal>> ConvertAsync(decimal amount, string fromCurrency, string toCurrency, CancellationToken ct = default);
}
