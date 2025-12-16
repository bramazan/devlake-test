using Microsoft.EntityFrameworkCore;
using Payment.Domain.Entities;
using Payment.Infrastructure.Persistence;
using Payment.Infrastructure.Routing.Strategies;
using Xunit;

namespace Payment.Infrastructure.Tests.Routing;

public class CostRoutingStrategyTests
{
    private readonly ApplicationDbContext _dbContext;
    private readonly CostRoutingStrategy _strategy;

    public CostRoutingStrategyTests()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
        
        _dbContext = new ApplicationDbContext(options);
        _strategy = new CostRoutingStrategy(_dbContext);
    }

    [Fact]
    public async Task ExecuteAsync_ShouldReturnBanksOrderedByCost()
    {
        // Arrange
        // Cheap
        _dbContext.CommissionRates.Add(new CommissionRate 
        { 
            BankCode = "BANK-CHEAP", 
            Rate = 1.00m, 
            FixedFee = 0,
            Installment = 1
        });
        // Expensive
        _dbContext.CommissionRates.Add(new CommissionRate 
        { 
            BankCode = "BANK-EXPENSIVE", 
            Rate = 2.00m, 
            FixedFee = 0,
            Installment = 1
        });
        
        await _dbContext.SaveChangesAsync();

        // Act
        var result = await _strategy.ExecuteAsync("123456", 100m, null, CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        var list = result.Value.ToList();
        Assert.Equal("BANK-CHEAP", list[0]);
        Assert.Equal("BANK-EXPENSIVE", list[1]);
    }
    
    [Fact]
    public async Task ExecuteAsync_ShouldFilterByInstallment()
    {
        // Arrange
        _dbContext.CommissionRates.Add(new CommissionRate 
        { 
            BankCode = "BANK-INSTALLMENT-2", 
            Rate = 1.00m, 
            Installment = 2 
        });
        
        await _dbContext.SaveChangesAsync();

        // Act
        var result = await _strategy.ExecuteAsync("123456", 100m, null, CancellationToken.None);

        // Assert
        // Should rely on Installment = 1 (Single Shot) for now as per MVP
        Assert.False(result.IsSuccess);
        Assert.Equal("Routing.NoRates", result.ErrorCode);
    }
}
