using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using Payment.Application.Interfaces;
using Payment.Domain.Entities;
using Payment.Domain.Interfaces;

namespace Payment.Infrastructure.Services;

/// <summary>
/// Database-backed currency service with in-memory caching.
/// Loads currency data from the database and caches it for fast lookups.
/// </summary>
public class CurrencyService : ICurrencyService
{
    private const string CacheKey = "CurrencyService_Currencies";
    private static readonly TimeSpan CacheDuration = TimeSpan.FromHours(1);
    
    private readonly IAppDbContext _dbContext;
    private readonly IMemoryCache _cache;
    private readonly ILogger<CurrencyService> _logger;

    public CurrencyService(IAppDbContext dbContext, IMemoryCache cache, ILogger<CurrencyService> logger)
    {
        _dbContext = dbContext;
        _cache = cache;
        _logger = logger;
    }

    public string? GetNumericCode(string alphaCode)
    {
        if (string.IsNullOrWhiteSpace(alphaCode))
            return null;

        var currencies = GetCachedCurrencies();
        return currencies.TryGetValue(alphaCode.ToUpperInvariant(), out var currency) 
            ? currency.NumericCode 
            : null;
    }

    public string? GetAlphaCode(string numericCode)
    {
        if (string.IsNullOrWhiteSpace(numericCode))
            return null;

        var currencies = GetCachedCurrencies();
        var currency = currencies.Values.FirstOrDefault(c => c.NumericCode == numericCode);
        return currency?.Code;
    }

    public bool IsSupported(string alphaCode)
    {
        if (string.IsNullOrWhiteSpace(alphaCode))
            return false;

        var currencies = GetCachedCurrencies();
        return currencies.TryGetValue(alphaCode.ToUpperInvariant(), out var currency) && currency.IsActive;
    }

    public Currency? GetCurrency(string alphaCode)
    {
        if (string.IsNullOrWhiteSpace(alphaCode))
            return null;

        var currencies = GetCachedCurrencies();
        return currencies.TryGetValue(alphaCode.ToUpperInvariant(), out var currency) ? currency : null;
    }

    public IReadOnlyCollection<Currency> GetActiveCurrencies()
    {
        var currencies = GetCachedCurrencies();
        return currencies.Values.Where(c => c.IsActive).ToList().AsReadOnly();
    }

    private Dictionary<string, Currency> GetCachedCurrencies()
    {
        return _cache.GetOrCreate(CacheKey, entry =>
        {
            entry.AbsoluteExpirationRelativeToNow = CacheDuration;
            
            _logger.LogInformation("Loading currencies from database into cache");
            
            var currencies = _dbContext.Currencies
                .AsNoTracking()
                .ToDictionary(c => c.Code, c => c, StringComparer.OrdinalIgnoreCase);
            
            _logger.LogInformation("Loaded {Count} currencies into cache", currencies.Count);
            
            return currencies;
        }) ?? new Dictionary<string, Currency>();
    }
}
