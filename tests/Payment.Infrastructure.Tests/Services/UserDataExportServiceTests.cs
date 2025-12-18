using Microsoft.EntityFrameworkCore;
using Payment.Domain.Entities;
using Payment.Domain.ValueObjects;
using Payment.Infrastructure.Persistence;
using Payment.Infrastructure.Services;
using System;
using System.Text.Json;
using System.Threading.Tasks;
using Xunit;

namespace Payment.Infrastructure.Tests.Services;

public class UserDataExportServiceTests
{
    private ApplicationDbContext CreateDbContext()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
        return new ApplicationDbContext(options);
    }

    [Fact]
    public async Task ExportMerchantDataAsync_ShouldReturnJsonBytes()
    {
        // Arrange
        using var context = CreateDbContext();
        var service = new UserDataExportService(context);

        var address = new AddressInfo("Test Street", "Test City", "Test Country", "123456", "Test District");
        var merchant = new Merchant("Export Merchant", "1234567890", "5000", "export@payment.com", "5551112233", address, false);
        
        context.Merchants.Add(merchant);
        await context.SaveChangesAsync();

        // Act
        var bytes = await service.ExportMerchantDataAsync(merchant.Id);

        // Assert
        Assert.NotNull(bytes);
        Assert.NotEmpty(bytes);

        var json = System.Text.Encoding.UTF8.GetString(bytes);
        Assert.Contains("Export Merchant", json);
        Assert.Contains("export@payment.com", json);
    }

    [Fact]
    public async Task ExportMerchantDataAsync_ShouldThrow_WhenMerchantNotFound()
    {
        // Arrange
        using var context = CreateDbContext();
        var service = new UserDataExportService(context);

        // Act & Assert
        await Assert.ThrowsAsync<KeyNotFoundException>(() => 
            service.ExportMerchantDataAsync(Guid.NewGuid()));
    }
}
