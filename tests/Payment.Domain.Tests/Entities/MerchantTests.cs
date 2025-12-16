using Payment.Domain.Entities;
using Payment.Domain.Enums;
using Payment.Domain.ValueObjects;
using Xunit;

namespace Payment.Domain.Tests.Entities;

public class MerchantTests
{
    [Fact]
    public void Constructor_ShouldCreateMerchant_WhenValid()
    {
        // Arrange
        var address = new AddressInfo("Istanbul", "Sisli", "TUR", "34394", "Merkez Mah.");
        
        // Act
        var merchant = new Merchant(
            "Test Merchant",
            "1234567890",
            "5411",
            "test@merchant.com",
            "905550000000",
            address,
            false
        );

        // Assert
        Assert.NotNull(merchant);
        Assert.Equal("Test Merchant", merchant.Name);
        Assert.Equal("1234567890", merchant.TaxId);
        Assert.Equal(MerchantStatus.Active, merchant.Status);
        Assert.True(merchant.IsActive);
        Assert.Equal(address, merchant.Address);
    }

    [Fact]
    public void Update_ShouldUpdateMerchantDetails()
    {
        // Arrange
        var address = new AddressInfo("Istanbul", "Sisli", "TUR", "34394", "Merkez Mah.");
        var merchant = new Merchant(
            "Test Merchant",
            "1234567890",
            "5411",
            "test@merchant.com",
            "905550000000",
            address,
            false
        );

        var newAddress = new AddressInfo("Izmir", "Karsiyaka", "TUR", "35000", "Yali Mah.");

        // Act
        merchant.Update(
            "Updated Name",
            "updated@email.com",
            "905330000000",
            newAddress,
            "https://new.url",
            "{}",
            true,
            MerchantStatus.Passive
        );

        // Assert
        Assert.Equal("Updated Name", merchant.Name);
        Assert.Equal("updated@email.com", merchant.Email);
        Assert.Equal(newAddress, merchant.Address);
        Assert.Equal(MerchantStatus.Passive, merchant.Status);
    }
}
