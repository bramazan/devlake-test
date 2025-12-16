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

    public async Task<Result<IEnumerable<string>>> ExecuteAsync(string binNumber, string? merchantId, CancellationToken cancellationToken)
    {
        var cacheKey = $"routing:rules:{binNumber}:{merchantId ?? "global"}";

        if (_cache.TryGetValue(cacheKey, out IEnumerable<string>? cachedConnectorCodes))
        {
            if (cachedConnectorCodes == null || !cachedConnectorCodes.Any())
            {
                return Result<IEnumerable<string>>.Failure("No rule found", "Routing.NoRule", "NotFound");
            }
            return Result<IEnumerable<string>>.Success(cachedConnectorCodes);
        }

        // Query active rules for this BIN matching (MerchantId == null OR MerchantId == merchantId)
        var rules = await _dbContext.RoutingRules
            .Where(r => r.IsActive && r.BinNumber == binNumber && (r.MerchantId == null || r.MerchantId == merchantId))
            .OrderByDescending(r => r.Priority)
            .ToListAsync(cancellationToken);

        if (rules.Any())
        {
            var codes = rules.Select(r => r.TargetConnectorCode).ToList();
            _cache.Set(cacheKey, codes, TimeSpan.FromMinutes(10));
            return Result<IEnumerable<string>>.Success(codes);
        }

        _cache.Set(cacheKey, Enumerable.Empty<string>(), TimeSpan.FromMinutes(5));
        return Result<IEnumerable<string>>.Failure("No rule found", "Routing.NoRule", "NotFound");
    }
}
