using Microsoft.EntityFrameworkCore;
using Payment.Application.Interfaces;
using Payment.Contract.Common;
using Payment.Infrastructure.Persistence;

namespace Payment.Infrastructure.Routing.Strategies;

/// <summary>
/// Merchant preference routing strategy.
/// Note: PreferredBankCode was removed from Merchant entity in data model v2.
/// This strategy now returns no preference.
/// TODO: Consider removal or reimplementation with different mechanism.
/// </summary>
public class MerchantPreferenceRoutingStrategy : IRoutingStrategy
{
    private readonly ApplicationDbContext _dbContext;

    public MerchantPreferenceRoutingStrategy(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public int Priority => 20;

    public Task<bool> CanHandleAsync(string binNumber, decimal amount, string currency, string? merchantId, CancellationToken cancellationToken)
    {
        // PreferredBankCode removed - this strategy no longer applies
        return Task.FromResult(false);
    }

    public Task<Result<IEnumerable<string>>> ExecuteAsync(string binNumber, decimal amount, string currency, string? merchantId, CancellationToken cancellationToken)
    {
        // PreferredBankCode was removed from Merchant entity
        return Task.FromResult(Result<IEnumerable<string>>.Failure("No preference set", "Routing.NoPreference", "NotFound"));
    }
}
