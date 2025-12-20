using Payment.Domain.Entities;
using Xunit;

namespace Payment.Domain.Tests.Entities;

public class BinTests
{
    [Fact]
    public void Constructor_ShouldCreateBin_WhenValidRangeProvided()
    {
        // Arrange
        long binRangeMin = 510153;
        long binRangeMax = 510159;
        var bankCode = "0064";
        var cardBrand = "Visa";
        var cardType = "Credit";

        // Act
        var bin = new Bin(binRangeMin, binRangeMax, bankCode, cardBrand, cardType, false, true);

        // Assert
        Assert.NotNull(bin);
        Assert.Equal(binRangeMin, bin.BinRangeMin);
        Assert.Equal(binRangeMax, bin.BinRangeMax);
        Assert.Equal(bankCode, bin.BankCode);
        Assert.Equal(cardBrand, bin.CardBrand);
    }

    [Fact]
    public void Constructor_ShouldCreateBin_WhenSingleValueRange()
    {
        // Arrange - Min == Max for single BIN code
        long binValue = 454545;

        // Act
        var bin = new Bin(binValue, binValue, "0064", "Visa", "Credit", false, true);

        // Assert
        Assert.NotNull(bin);
        Assert.Equal(binValue, bin.BinRangeMin);
        Assert.Equal(binValue, bin.BinRangeMax);
    }

    [Fact]
    public void Constructor_ShouldCreateBin_When8DigitRangeProvided()
    {
        // Arrange
        long binRangeMin = 51015300;
        long binRangeMax = 51015399;

        // Act
        var bin = new Bin(binRangeMin, binRangeMax, "0046", "MasterCard", "Credit", true, true);

        // Assert
        Assert.NotNull(bin);
        Assert.Equal(binRangeMin, bin.BinRangeMin);
        Assert.Equal(binRangeMax, bin.BinRangeMax);
    }

    [Fact]
    public void Constructor_ShouldThrowArgumentException_WhenMinGreaterThanMax()
    {
        // Arrange
        long binRangeMin = 510159;
        long binRangeMax = 510153; // Invalid: Min > Max

        // Act & Assert
        var exception = Assert.Throws<ArgumentException>(() => 
            new Bin(binRangeMin, binRangeMax, "0064", "Visa", "Credit", false, true));
        
        Assert.Contains("BinRangeMin", exception.Message);
        Assert.Contains("cannot be greater than", exception.Message);
    }

    [Theory]
    [InlineData(12345)]    // 5 digits
    [InlineData(1234567)]  // 7 digits
    [InlineData(123456789)] // 9 digits
    public void Constructor_ShouldThrowArgumentException_WhenMinHasInvalidLength(long invalidMin)
    {
        // Act & Assert
        var exception = Assert.Throws<ArgumentException>(() => 
            new Bin(invalidMin, 454545, "0064", "Visa", "Credit", false, true));
        
        Assert.Contains("6 or 8 digits", exception.Message);
    }

    [Theory]
    [InlineData(12345)]    // 5 digits
    [InlineData(1234567)]  // 7 digits  
    [InlineData(123456789)] // 9 digits
    public void Constructor_ShouldThrowArgumentException_WhenMaxHasInvalidLength(long invalidMax)
    {
        // Act & Assert
        var exception = Assert.Throws<ArgumentException>(() => 
            new Bin(454545, invalidMax, "0064", "Visa", "Credit", false, true));
        
        Assert.Contains("6 or 8 digits", exception.Message);
    }

    [Fact]
    public void Constructor_ShouldThrowArgumentException_WhenMinAndMaxHaveDifferentLengths()
    {
        // Arrange
        long binRangeMin = 454545;    // 6 digits
        long binRangeMax = 51015399;  // 8 digits

        // Act & Assert
        var exception = Assert.Throws<ArgumentException>(() => 
            new Bin(binRangeMin, binRangeMax, "0064", "Visa", "Credit", false, true));
        
        Assert.Contains("same length", exception.Message);
    }

    [Fact]
    public void Constructor_ShouldThrowArgumentException_WhenBankCodeEmpty()
    {
        // Act & Assert
        Assert.Throws<ArgumentException>(() => 
            new Bin(454545, 454545, "", "Visa", "Credit", false, true));
    }

    [Fact]
    public void Update_ShouldUpdateBinProperties_WhenValidRangeProvided()
    {
        // Arrange
        var bin = new Bin(454545, 454545, "0064", "Visa", "Credit", false, true);
        long newMin = 510153;
        long newMax = 510159;

        // Act
        bin.Update(newMin, newMax, "0046", "MasterCard", "Debit", true, false);

        // Assert
        Assert.Equal(newMin, bin.BinRangeMin);
        Assert.Equal(newMax, bin.BinRangeMax);
        Assert.Equal("0046", bin.BankCode);
        Assert.Equal("MasterCard", bin.CardBrand);
        Assert.Equal("Debit", bin.CardType);
        Assert.True(bin.IsCommercial);
        Assert.False(bin.IsTurkish);
    }

    [Fact]
    public void Update_ShouldThrowArgumentException_WhenMinGreaterThanMax()
    {
        // Arrange
        var bin = new Bin(454545, 454545, "0064", "Visa", "Credit", false, true);

        // Act & Assert
        Assert.Throws<ArgumentException>(() => 
            bin.Update(510159, 510153, "0046", "MasterCard", "Debit", true, false));
    }
}
