using Microsoft.EntityFrameworkCore;
using Payment.Domain.Entities;
using Payment.Domain.Enums;
using Payment.Domain.ValueObjects;
using Payment.Infrastructure.Persistence;
using Payment.Infrastructure.Services;
using System;
using System.Threading.Tasks;
using Xunit;

namespace Payment.Infrastructure.Tests.Services;

public class AnonymizationServiceTests
{
    private ApplicationDbContext CreateDbContext()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
        return new ApplicationDbContext(options);
    }

    [Fact]
    public async Task AnonymizeMerchantAsync_ShouldAnonymizePIIFields()
    {
        // Arrange
        using var context = CreateDbContext();
        var service = new AnonymizationService(context);

        var merchantId = Guid.NewGuid();
        var address = new AddressInfo("Test Street", "Test City", "Test Country", "123456", "Test District");
        var merchant = new Merchant("Test Merchant", "1234567890", "5000", "test@payment.com", "5551112233", address, false);
        
        // Use reflection to set private ID if needed, or rely on EF Core setting it if relying on Db.
        // But Merchant defaults to auto-gen ID usually? Check Merchant.cs again. It inherits BaseEntity.
        // BaseEntity usually has public Id setter or protected.
        // Actually, let's just add it to context, SaveChanges will generate ID if configured, but BaseEntity usually initializes ID.
        // Assuming BaseEntity has Id.

        // Force set ID for predictability if setter is private/init
        // We can just add it and read the ID.
        context.Merchants.Add(merchant);
        await context.SaveChangesAsync();
        merchantId = merchant.Id;

        // Act
        await service.AnonymizeMerchantAsync(merchantId);

        // Assert
        var anonymizedMerchant = await context.Merchants.FindAsync(merchantId);
        Assert.NotNull(anonymizedMerchant);
        Assert.Equal("Deleted Merchant", anonymizedMerchant.Name);
        Assert.Equal("0000000000", anonymizedMerchant.TaxId);
        Assert.Equal("0000000000", anonymizedMerchant.ContactPhone);
        Assert.StartsWith("deleted_", anonymizedMerchant.Email);
        Assert.EndsWith("@privacy.com", anonymizedMerchant.Email);
        Assert.Equal("Deleted", anonymizedMerchant.Address.City);
        Assert.Equal(MerchantStatus.Passive, anonymizedMerchant.Status);
        Assert.False(anonymizedMerchant.IsActive);
    }

    [Fact]
    public async Task AnonymizeMerchantAsync_ShouldThrow_WhenMerchantNotFound()
    {
        // Arrange
        using var context = CreateDbContext();
        var service = new AnonymizationService(context);

        // Act & Assert
        await Assert.ThrowsAsync<KeyNotFoundException>(() => 
            service.AnonymizeMerchantAsync(Guid.NewGuid()));
    }
}
