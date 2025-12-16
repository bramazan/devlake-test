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
        var result = await _strategy.ExecuteAsync("123456", 100m, null, CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Contains("test-connector", result.Value);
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
        var result = await _strategy.ExecuteAsync("123456", 100m, null, CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Contains("high-connector", result.Value);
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
        var resultM1 = await _strategy.ExecuteAsync("123456", 100m, "M1", CancellationToken.None);
        
        // Act - Call for Merchant M2 (should fallback to global if M2 specific doesn't exist, wait logic:
        // Logic filters (MerchantId == null OR MerchantId == merchantId).
        // So for M2, it will see Global (priority 50).
        var resultM2 = await _strategy.ExecuteAsync("123456", 100m, "M2", CancellationToken.None);

        // Assert
        Assert.Contains("merchant", resultM1.Value);
        Assert.Contains("global", resultM2.Value);
    }

    [Fact]
    public async Task ExecuteAsync_ShouldReturnFailure_WhenNoRuleExists()
    {
        // Act
        var result = await _strategy.ExecuteAsync("999999", 100m, null, CancellationToken.None);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal("Routing.NoRule", result.ErrorCode);
    }

    [Fact]
    public async Task ExecuteAsync_ShouldFilterByAmount()
    {
        // Arrange
        var ruleSmall = RoutingRule.Create("Small Amount", "123456", "small-connector", 10, minAmount: 0, maxAmount: 100);
        var ruleLarge = RoutingRule.Create("Large Amount", "123456", "large-connector", 10, minAmount: 101, maxAmount: 1000);
        var ruleNoLimit = RoutingRule.Create("No Limit", "123456", "any-connector", 5); // Lower priority

        _dbContext.RoutingRules.AddRange(ruleSmall, ruleLarge, ruleNoLimit);
        await _dbContext.SaveChangesAsync();

        // Act 1: Amount 50 -> Should match Small (Priority 10)
        var resultSmall = await _strategy.ExecuteAsync("123456", 50m, null, CancellationToken.None);

        // Act 2: Amount 150 -> Should match Large (Priority 10)
        var resultLarge = await _strategy.ExecuteAsync("123456", 150m, null, CancellationToken.None);

        // Act 3: Amount 5000 -> Should match NoLimit (Priority 5, because Large max is 1000)
        var resultHuge = await _strategy.ExecuteAsync("123456", 5000m, null, CancellationToken.None);

        // Assert
        Assert.True(resultSmall.IsSuccess);
        Assert.Contains("small-connector", resultSmall.Value);
        Assert.DoesNotContain("large-connector", resultSmall.Value);

        Assert.True(resultLarge.IsSuccess);
        Assert.Contains("large-connector", resultLarge.Value);
        Assert.DoesNotContain("small-connector", resultLarge.Value);

        Assert.True(resultHuge.IsSuccess);
        Assert.Contains("any-connector", resultHuge.Value);
    }
}
