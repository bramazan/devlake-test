using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Payment.Application.Interfaces;
using Payment.Contract.Common;
using Payment.Infrastructure.Persistence;

namespace Payment.Infrastructure.Routing.Strategies;

public class PriorityRoutingStrategy : IRoutingStrategy
{
    private readonly ApplicationDbContext _dbContext;
    private readonly IMemoryCache _cache;

    public PriorityRoutingStrategy(ApplicationDbContext dbContext, IMemoryCache cache)
    {
        _dbContext = dbContext;
        _cache = cache;
    }

    public int Priority => 100;

    public Task<bool> CanHandleAsync(string binNumber, string? merchantId, CancellationToken cancellationToken)
    {
        // This strategy attempts to find a rule for any BIN.
        // If no rule exists, ExecuteAsync receives Not Found, and Router continues.
        return Task.FromResult(true);
    }

    public async Task<Result<string>> ExecuteAsync(string binNumber, string? merchantId, CancellationToken cancellationToken)
    {
        var cacheKey = $"routing:rules:{binNumber}:{merchantId ?? "global"}";

        if (_cache.TryGetValue(cacheKey, out string? cachedConnectorCode))
        {
            if (cachedConnectorCode == "NO_RULE")
            {
                return Result<string>.Failure("No rule found", "Routing.NoRule", "NotFound");
            }
            return Result<string>.Success(cachedConnectorCode!);
        }

        // Query active rules for this BIN matching (MerchantId == null OR MerchantId == merchantId)
        var rules = await _dbContext.RoutingRules
            .Where(r => r.IsActive && r.BinNumber == binNumber && (r.MerchantId == null || r.MerchantId == merchantId))
            .OrderByDescending(r => r.Priority)
            .ToListAsync(cancellationToken);

        var bestRule = rules.FirstOrDefault();

        if (bestRule != null)
        {
            _cache.Set(cacheKey, bestRule.TargetConnectorCode, TimeSpan.FromMinutes(10));
            return Result<string>.Success(bestRule.TargetConnectorCode);
        }

        _cache.Set(cacheKey, "NO_RULE", TimeSpan.FromMinutes(5));
        return Result<string>.Failure("No rule found", "Routing.NoRule", "NotFound");
    }
}
