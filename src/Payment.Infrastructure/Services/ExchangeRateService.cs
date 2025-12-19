using Payment.Application.Interfaces;
using Payment.Contract.Common;

namespace Payment.Infrastructure.Services;

public class ExchangeRateService : IExchangeRateService
{
    // Fixed rates for MVP (relative to TRY)
    private readonly Dictionary<string, decimal> _ratesToTry = new()
    {
        { "TRY", 1.0m },
        { "USD", 34.50m },
        { "EUR", 37.20m }
    };

    public Task<Result<decimal>> GetExchangeRateAsync(string fromCurrency, string toCurrency, CancellationToken ct = default)
    {
        if (!_ratesToTry.ContainsKey(fromCurrency) || !_ratesToTry.ContainsKey(toCurrency))
        {
            return Task.FromResult(Result<decimal>.Failure(
                $"Exchange rate not supported for {fromCurrency} to {toCurrency}", 
                "ExchangeRate.NotSupported", 
                "Validation"));
        }

        // Calculate rate: from -> TRY -> to
        var fromRate = _ratesToTry[fromCurrency];
        var toRate = _ratesToTry[toCurrency];
        
        var finalRate = fromRate / toRate;
        
        return Task.FromResult(Result<decimal>.Success(finalRate));
    }

    public async Task<Result<decimal>> ConvertAsync(decimal amount, string fromCurrency, string toCurrency, CancellationToken ct = default)
    {
        var rateResult = await GetExchangeRateAsync(fromCurrency, toCurrency, ct);
        if (!rateResult.IsSuccess)
        {
            return Result<decimal>.Failure(rateResult.Error!, rateResult.ErrorCode!, rateResult.ErrorCategory!);
        }

        var convertedAmount = amount * rateResult.Value;
        return Result<decimal>.Success(Math.Round(convertedAmount, 4));
    }
}
