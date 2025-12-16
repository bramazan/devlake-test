using Microsoft.Extensions.Caching.Memory;
using Microsoft.EntityFrameworkCore;
using Moq;
using Payment.Infrastructure.Persistence;
using Payment.Infrastructure.Routing.Strategies;
using Payment.Domain.Entities;
using Xunit;

namespace Payment.Infrastructure.Tests.Routing;

public class PriorityRoutingStrategyTests
{
    private readonly ApplicationDbContext _dbContext;
    private readonly IMemoryCache _cache;
    private readonly PriorityRoutingStrategy _strategy;

    public PriorityRoutingStrategyTests()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
        
        _dbContext = new ApplicationDbContext(options);
        _cache = new MemoryCache(new MemoryCacheOptions());
        _strategy = new PriorityRoutingStrategy(_dbContext, _cache);
    }

    [Fact]
    public async Task ExecuteAsync_ShouldReturnTargetConnector_WhenRuleExists()
    {
        // Arrange
        var rule = RoutingRule.Create("Test Rule", "123456", "test-connector", 100);
        _dbContext.RoutingRules.Add(rule);
        await _dbContext.SaveChangesAsync();

        // Act
        var result = await _strategy.ExecuteAsync("123456", null, CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal("test-connector", result.Value);
    }

    [Fact]
    public async Task ExecuteAsync_ShouldReturnHighestPriority_WhenMultipleRulesExist()
    {
        // Arrange
        var ruleLow = RoutingRule.Create("Low Priority", "123456", "low-connector", 10);
        var ruleHigh = RoutingRule.Create("High Priority", "123456", "high-connector", 100);
        _dbContext.RoutingRules.AddRange(ruleLow, ruleHigh);
        await _dbContext.SaveChangesAsync();

        // Act
        var result = await _strategy.ExecuteAsync("123456", null, CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal("high-connector", result.Value);
    }

    [Fact]
    public async Task ExecuteAsync_ShouldIdentifyGlobalVsMerchantRule()
    {
        // Arrange
        // Global Rule (MerchantId = null) priority 50
        var globalRule = RoutingRule.Create("Global", "123456", "global", 50);
        // Merchant Rule (MerchantId = "M1") priority 100
        var merchantRule = RoutingRule.Create("Merchant", "123456", "merchant", 100, merchantId: "M1");
        
        _dbContext.RoutingRules.AddRange(globalRule, merchantRule);
        await _dbContext.SaveChangesAsync();

        // Act - Call for Merchant M1
        var resultM1 = await _strategy.ExecuteAsync("123456", "M1", CancellationToken.None);
        
        // Act - Call for Merchant M2 (should fallback to global if M2 specific doesn't exist, wait logic:
        // Logic filters (MerchantId == null OR MerchantId == merchantId).
        // So for M2, it will see Global (priority 50).
        var resultM2 = await _strategy.ExecuteAsync("123456", "M2", CancellationToken.None);

        // Assert
        Assert.Equal("merchant", resultM1.Value);
        Assert.Equal("global", resultM2.Value);
    }

    [Fact]
    public async Task ExecuteAsync_ShouldReturnFailure_WhenNoRuleExists()
    {
        // Act
        var result = await _strategy.ExecuteAsync("999999", null, CancellationToken.None);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal("Routing.NoRule", result.ErrorCode);
    }
}
