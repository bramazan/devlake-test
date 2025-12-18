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

    public Task<bool> CanHandleAsync(string binNumber, decimal amount, string currency, string? merchantId, CancellationToken cancellationToken)
    {
        return Task.FromResult(true);
    }

    public async Task<Result<IEnumerable<string>>> ExecuteAsync(string binNumber, decimal amount, string currency, string? merchantId, CancellationToken cancellationToken)
    {
        var rates = await _dbContext.CommissionRates
            .Where(r => r.Installment == 1 && r.Currency == currency && r.IsActive)
            .OrderBy(r => r.Rate)
            .ThenBy(r => r.FixedFee)
            .ToListAsync(cancellationToken);

        if (!rates.Any())
        {
            return Result<IEnumerable<string>>.Failure("No commission rates found", "Routing.NoRates", "Configuration");
        }

        var bankCodes = rates.Select(r => r.BankCode).Distinct().ToList();
        return Result<IEnumerable<string>>.Success(bankCodes);
    }
}
