using Microsoft.EntityFrameworkCore;
using Payment.Application.Interfaces;
using Payment.Contract.Common;
using Payment.Infrastructure.Persistence;

namespace Payment.Infrastructure.Routing.Strategies;

public class CostRoutingStrategy : IRoutingStrategy
{
    private readonly ApplicationDbContext _dbContext;

    public CostRoutingStrategy(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public int Priority => 10;

    public Task<bool> CanHandleAsync(string binNumber, decimal amount, string? merchantId, CancellationToken cancellationToken)
    {
        // Cost strategy attempts to route everything if preference didn't catch it
        return Task.FromResult(true);
    }

    public async Task<Result<IEnumerable<string>>> ExecuteAsync(string binNumber, decimal amount, string? merchantId, CancellationToken cancellationToken)
    {
        // MVP: Fetch all rates for Single Shot (Installment=1)
        // Check if DB has rates
        var rates = await _dbContext.CommissionRates
            .Where(r => r.Installment == 1)
            .OrderBy(r => r.Rate)
            .ThenBy(r => r.FixedFee)
            .ToListAsync(cancellationToken);

        if (!rates.Any())
        {
            // If no rates defined, we can't route by cost.
            return Result<IEnumerable<string>>.Failure("No commission rates found", "Routing.NoRates", "Configuration");
        }

        // Return unique bank codes ordered by cost
        var bankCodes = rates.Select(r => r.BankCode).Distinct().ToList();
        return Result<IEnumerable<string>>.Success(bankCodes);
    }
}
