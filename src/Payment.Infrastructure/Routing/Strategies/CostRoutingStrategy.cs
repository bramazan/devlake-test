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
        var rates = await _dbContext.BankCommissionRates
            .Include(r => r.Bank)
            .Where(r => r.InstallmentCount == 1) // Currency removed from entity per DBML
            .OrderBy(r => r.CommissionRate)
            .ThenBy(r => r.FixedFee)
            .ToListAsync(cancellationToken);

        if (!rates.Any())
        {
            return Result<IEnumerable<string>>.Failure("No commission rates found", "Routing.NoRates", "Configuration");
        }

        var bankCodes = rates.Select(r => r.Bank.Code).Distinct().ToList();
        return Result<IEnumerable<string>>.Success(bankCodes);
    }
}
