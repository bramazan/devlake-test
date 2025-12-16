using Payment.Domain.Enums;
using Payment.Domain.Services;
using Xunit;

namespace Payment.Domain.Tests.Services;

public class MerchantParameterServiceTests
{
    private readonly IMerchantParameterService _service;

    public MerchantParameterServiceTests()
    {
        _service = new MerchantParameterService();
    }

    [Theory]
    [InlineData("12345678901", MerchantType.Private)] // 11 digits
    [InlineData("1234567890", MerchantType.Corporate)] // 10 digits
    public void GetMerchantType_ShouldReturnCorrectType_BasedOnTaxIdLength(string taxId, MerchantType expectedType)
    {
        // Act
        var result = _service.GetMerchantType(taxId);

        // Assert
        Assert.Equal(expectedType, result);
    }

    [Fact]
    public void GenerateSubMerchantKey_ShouldReturnCorrectFormat()
    {
        // Arrange
        string taxId = "1234567890";

        // Act
        var key = _service.GenerateSubMerchantKey(taxId);

        // Assert
        Assert.Equal("M_1234567890", key);
    }

    [Theory]
    [InlineData("5411", true)]
    [InlineData("123", false)] // Too short
    [InlineData("12345", false)] // Too long
    [InlineData("ABCD", false)] // Not digit
    [InlineData("", false)] // Empty
    public void ValidateMcc_ShouldValidateFormat(string mcc, bool expected)
    {
        // Act
        var result = _service.ValidateMcc(mcc);

        // Assert
        Assert.Equal(expected, result);
    }
}
