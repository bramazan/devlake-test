using Microsoft.EntityFrameworkCore;
using Payment.Application.Interfaces;
using Payment.Contract.Common;
using Payment.Infrastructure.Persistence;

namespace Payment.Infrastructure.Routing.Strategies;

public class MerchantPreferenceRoutingStrategy : IRoutingStrategy
{
    private readonly ApplicationDbContext _dbContext;

    public MerchantPreferenceRoutingStrategy(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    // Higher than Cost (10) and Bin (5?), but maybe lower than PriorityRule (100)?
    // Let's say Preference overrides general rules? Or Rules override preference?
    // Design said Priority 20.
    public int Priority => 20;

    public Task<bool> CanHandleAsync(string binNumber, decimal amount, string? merchantId, CancellationToken cancellationToken)
    {
        return Task.FromResult(!string.IsNullOrEmpty(merchantId));
    }

    public async Task<Result<IEnumerable<string>>> ExecuteAsync(string binNumber, decimal amount, string? merchantId, CancellationToken cancellationToken)
    {
        if (string.IsNullOrEmpty(merchantId) || !Guid.TryParse(merchantId, out var mId))
        {
            return Result<IEnumerable<string>>.Failure("Invalid merchant ID", "Routing.InvalidMerchant", "Validation");
        }

        var merchant = await _dbContext.Merchants
            .FirstOrDefaultAsync(m => m.Id == mId, cancellationToken);

        if (merchant != null && !string.IsNullOrEmpty(merchant.PreferredBankCode))
        {
            return Result<IEnumerable<string>>.Success(new[] { merchant.PreferredBankCode });
        }

        return Result<IEnumerable<string>>.Failure("No preference set", "Routing.NoPreference", "NotFound");
    }
}
