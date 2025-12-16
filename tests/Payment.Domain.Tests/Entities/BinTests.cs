using Payment.Domain.Entities;
using Xunit;

namespace Payment.Domain.Tests.Entities;

public class BinTests
{
    [Fact]
    public void Constructor_ShouldCreateBin_WhenValidArguments()
    {
        // Arrange
        var binCode = "454545";
        var bankCode = "0064";
        var cardBrand = "Visa";
        var cardType = "Credit";

        // Act
        var bin = new Bin(binCode, bankCode, cardBrand, cardType, false, true);

        // Assert
        Assert.NotNull(bin);
        Assert.Equal(binCode, bin.BinCode);
        Assert.Equal(bankCode, bin.BankCode);
        Assert.Equal(cardBrand, bin.CardBrand);
    }

    [Theory]
    [InlineData("")]
    [InlineData("123")]
    [InlineData("1234567")]
    [InlineData("123456789")]
    public void Constructor_ShouldThrowArgumentException_WhenBinCodeInvalid(string invalidBinCode)
    {
        // Act & Assert
        Assert.Throws<ArgumentException>(() => new Bin(invalidBinCode, "0064", "Visa", "Credit", false, true));
    }

    [Fact]
    public void Constructor_ShouldThrowArgumentException_WhenBankCodeEmpty()
    {
        // Act & Assert
        Assert.Throws<ArgumentException>(() => new Bin("454545", "", "Visa", "Credit", false, true));
    }
}
