using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Payment.Application.Interfaces;
using Payment.Contract.Common;
using Payment.Infrastructure.Persistence;
using System.Text.Json;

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

    public Task<bool> CanHandleAsync(string binNumber, decimal amount, string currency, string? merchantId, CancellationToken cancellationToken)
    {
        return Task.FromResult(true);
    }

    public async Task<Result<IEnumerable<string>>> ExecuteAsync(string binNumber, decimal amount, string currency, string? merchantId, CancellationToken cancellationToken)
    {
        var cacheKey = $"routing:rules:{binNumber}:{currency}:{merchantId ?? "global"}";

        if (!_cache.TryGetValue(cacheKey, out List<string>? connectorCodes))
        {
            var rules = await _dbContext.RoutingRules
                .Include(r => r.TargetConnectorConfig)
                    .ThenInclude(c => c.Connector)
                .AsNoTracking()
                .Where(r => r.IsActive)
                .OrderBy(r => r.Priority) // Lower number = higher priority
                .ToListAsync(cancellationToken);

            connectorCodes = rules
                .Where(r => MatchConditions(r.Conditions, binNumber, amount, currency, merchantId))
                .Select(r => r.TargetConnectorConfig.Connector?.Name)
                .Where(name => !string.IsNullOrEmpty(name))
                .Cast<string>()
                .Distinct()
                .ToList();

            _cache.Set(cacheKey, connectorCodes, TimeSpan.FromMinutes(10));
        }

        if (connectorCodes == null || !connectorCodes.Any())
        {
            return Result<IEnumerable<string>>.Failure("No matching rule found", "Routing.NoRule", "NotFound");
        }

        return Result<IEnumerable<string>>.Success(connectorCodes);
    }

    private bool MatchConditions(string conditionsJson, string binNumber, decimal amount, string currency, string? merchantId)
    {
        if (string.IsNullOrWhiteSpace(conditionsJson) || conditionsJson == "{}") return true;

        try
        {
            using var doc = JsonDocument.Parse(conditionsJson);
            var root = doc.RootElement;

            if (root.TryGetProperty("binNumber", out var binProp))
            {
                var val = binProp.GetString();
                if (!string.IsNullOrEmpty(val) && val != "*" && !binNumber.StartsWith(val)) return false;
            }

            if (root.TryGetProperty("currency", out var currProp))
            {
                var val = currProp.GetString();
                if (!string.IsNullOrEmpty(val) && val != currency) return false;
            }

            if (root.TryGetProperty("merchantId", out var merchProp))
            {
                var val = merchProp.GetString();
                if (!string.IsNullOrEmpty(val) && val != merchantId) return false;
            }

            if (root.TryGetProperty("minAmount", out var minProp))
            {
                if (minProp.GetDecimal() > amount) return false;
            }

            if (root.TryGetProperty("maxAmount", out var maxProp))
            {
                if (maxProp.GetDecimal() < amount) return false;
            }

            return true;
        }
        catch
        {
            return false;
        }
    }
}


