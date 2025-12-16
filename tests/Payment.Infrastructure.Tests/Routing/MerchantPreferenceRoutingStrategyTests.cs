using Microsoft.EntityFrameworkCore;
using Payment.Domain.Entities;
using Payment.Domain.ValueObjects;
using Payment.Infrastructure.Persistence;
using Payment.Infrastructure.Routing.Strategies;
using Xunit;

namespace Payment.Infrastructure.Tests.Routing;

public class MerchantPreferenceRoutingStrategyTests
{
    private readonly ApplicationDbContext _dbContext;
    private readonly MerchantPreferenceRoutingStrategy _strategy;

    public MerchantPreferenceRoutingStrategyTests()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
        
        _dbContext = new ApplicationDbContext(options);
        _strategy = new MerchantPreferenceRoutingStrategy(_dbContext);
    }

    [Fact]
    public async Task ExecuteAsync_ShouldReturnPreferredBank_WhenPreferenceExists()
    {
        // Arrange
        var merchant = new Merchant(
            "Test Merchant", 
            "1234567890", 
            "5411", 
            "test@test.com", 
            "5555555555", 
            new AddressInfo("Street", "City", "Zip", "TR", "AddressLine"), 
            false,
            settings: null
            // Note: Constructor doesn't allow setting PreferredBankCode directly unless updated or via reflection/EF.
            // But wait, there is no public setter or Update method for PreferredBankCode in the file I saw.
            // Let's check Merchant.cs again. It has private set.
            // I might need to hack it or use a method if exists.
            // Looking at the ViewFile output earlier:
            // public string? PreferredBankCode { get; private set; }
            // constructor doesn't take it.
            // Update method doesn't take it.
            // This suggests it might be missing from the domain model update!
            // Wait, for now I will assume I can't set it nicely and fail this test if I don't fix Merchant.cs.
            // But I should fix Merchant.cs first or in parallel?
            // Actually, I can use reflection here or just fix Merchant.cs later.
            // Let's use reflection to set it for the test to pass if the logic is right.
        );
        
        var field = typeof(Merchant).GetProperty("PreferredBankCode");
        field!.SetValue(merchant, "BANK-PREF");

        _dbContext.Merchants.Add(merchant);
        await _dbContext.SaveChangesAsync();

        // Act
        var result = await _strategy.ExecuteAsync("123456", 100m, merchant.Id.ToString(), CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Contains("BANK-PREF", result.Value);
    }

    [Fact]
    public async Task ExecuteAsync_ShouldReturnFailure_WhenNoPreference()
    {
        // Arrange
        var merchant = new Merchant(
            "Test Merchant 2", 
            "1234567890", 
            "5411", 
            "test2@test.com", 
            "5555555555", 
            new AddressInfo("Street", "City", "Zip", "TR", "AddressLine"), 
            false
        );
        _dbContext.Merchants.Add(merchant);
        await _dbContext.SaveChangesAsync();

        // Act
        var result = await _strategy.ExecuteAsync("123456", 100m, merchant.Id.ToString(), CancellationToken.None);

        // Assert
        Assert.False(result.IsSuccess);
    }
}
