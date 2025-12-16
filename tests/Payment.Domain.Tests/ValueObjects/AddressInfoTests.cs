using Payment.Domain.ValueObjects;
using Xunit;

namespace Payment.Domain.Tests.ValueObjects;

public class AddressInfoTests
{
    [Fact]
    public void Constructor_ShouldCreateAddressInfo_WhenValuesAreValid()
    {
        // Arrange
        var city = "Istanbul";
        var district = "Kadikoy";
        var country = "TUR";
        var zip = "34000";
        var line = "Bagdat Cad.";

        // Act
        var address = new AddressInfo(city, district, country, zip, line);

        // Assert
        Assert.Equal(city, address.City);
        Assert.Equal(district, address.District);
        Assert.Equal(country, address.Country);
        Assert.Equal(zip, address.PostalCode);
        Assert.Equal(line, address.AddressLine);
    }

    [Fact]
    public void AddressInfo_ShouldBeValueObject_EqualityCheck()
    {
        // Arrange
        var address1 = new AddressInfo("Istanbul", "Kadikoy", "TUR", "34000", "Line");
        var address2 = new AddressInfo("Istanbul", "Kadikoy", "TUR", "34000", "Line");
        var address3 = new AddressInfo("Ankara", "Cankaya", "TUR", "06000", "Line");

        // Act & Assert
        Assert.Equal(address1, address2);
        Assert.NotEqual(address1, address3);
    }
}
