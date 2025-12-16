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

    public Task<bool> CanHandleAsync(string binNumber, decimal amount, string? merchantId, CancellationToken cancellationToken)
    {
        // This strategy attempts to find a rule for any BIN.
        // If no rule exists, ExecuteAsync receives Not Found, and Router continues.
        return Task.FromResult(true);
    }

    public async Task<Result<IEnumerable<string>>> ExecuteAsync(string binNumber, decimal amount, string? merchantId, CancellationToken cancellationToken)
    {
        var cacheKey = $"routing:rules:{binNumber}:{merchantId ?? "global"}";

        if (!_cache.TryGetValue(cacheKey, out List<CachedRoutingRule>? cachedRules))
        {
            // Query active rules for this BIN matching (MerchantId == null OR MerchantId == merchantId)
            var rules = await _dbContext.RoutingRules
                .AsNoTracking()
                .Where(r => r.IsActive && r.BinNumber == binNumber && (r.MerchantId == null || r.MerchantId == merchantId))
                .OrderByDescending(r => r.Priority)
                .Select(r => new CachedRoutingRule
                {
                    TargetConnectorCode = r.TargetConnectorCode,
                    MinAmount = r.MinAmount,
                    MaxAmount = r.MaxAmount
                })
                .ToListAsync(cancellationToken);

            // Cache the rules (even if empty, to avoid DB hits)
            cachedRules = rules;
            _cache.Set(cacheKey, cachedRules, TimeSpan.FromMinutes(10));
        }

        if (cachedRules == null || !cachedRules.Any())
        {
            return Result<IEnumerable<string>>.Failure("No rule found", "Routing.NoRule", "NotFound");
        }

        // Filter by Amount in memory
        var matchingRules = cachedRules
            .Where(r => (r.MinAmount == null || r.MinAmount <= amount) &&
                        (r.MaxAmount == null || r.MaxAmount >= amount))
            .ToList();

        if (matchingRules.Any())
        {
            var codes = matchingRules.Select(r => r.TargetConnectorCode).ToList();
            return Result<IEnumerable<string>>.Success(codes);
        }

        return Result<IEnumerable<string>>.Failure("No matching rule for amount", "Routing.NoRuleForAmount", "NotFound");
    }

    private class CachedRoutingRule
    {
        public string TargetConnectorCode { get; set; } = string.Empty;
        public decimal? MinAmount { get; set; }
        public decimal? MaxAmount { get; set; }
    }
}
