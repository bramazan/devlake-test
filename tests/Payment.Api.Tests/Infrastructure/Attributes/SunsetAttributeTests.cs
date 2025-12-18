using Payment.Api.Infrastructure.Attributes;
using Xunit;

namespace Payment.Api.Tests.Infrastructure.Attributes;

public class SunsetAttributeTests
{
    [Fact]
    public void Constructor_ValidDate_ShouldParseDateCorrectly()
    {
        // Arrange
        var dateString = "2026-06-18";

        // Act
        var attribute = new SunsetAttribute(dateString);

        // Assert
        Assert.Equal(new DateTime(2026, 6, 18), attribute.SunsetDate.Date);
    }

    [Fact]
    public void Constructor_ValidDateWithTime_ShouldParseDateCorrectly()
    {
        // Arrange
        var dateString = "2026-06-18T15:30:00";

        // Act
        var attribute = new SunsetAttribute(dateString);

        // Assert
        Assert.Equal(new DateTime(2026, 6, 18, 15, 30, 0), attribute.SunsetDate);
    }

    [Fact]
    public void Constructor_InvalidDateFormat_ShouldThrowArgumentException()
    {
        // Arrange
        var invalidDate = "not-a-date";

        // Act & Assert
        var exception = Assert.Throws<ArgumentException>(() => new SunsetAttribute(invalidDate));
        Assert.Contains("Invalid sunset date format", exception.Message);
        Assert.Contains("not-a-date", exception.Message);
    }

    [Fact]
    public void Constructor_NullDate_ShouldThrowArgumentException()
    {
        // Act & Assert
        var exception = Assert.Throws<ArgumentException>(() => new SunsetAttribute(null!));
        Assert.Contains("cannot be null or empty", exception.Message);
    }

    [Fact]
    public void Constructor_EmptyDate_ShouldThrowArgumentException()
    {
        // Act & Assert
        var exception = Assert.Throws<ArgumentException>(() => new SunsetAttribute(string.Empty));
        Assert.Contains("cannot be null or empty", exception.Message);
    }

    [Fact]
    public void Constructor_WhitespaceDate_ShouldThrowArgumentException()
    {
        // Act & Assert
        var exception = Assert.Throws<ArgumentException>(() => new SunsetAttribute("   "));
        Assert.Contains("cannot be null or empty", exception.Message);
    }

    [Theory]
    [InlineData("2026-12-31")]
    [InlineData("2025-01-01")]
    [InlineData("2030-06-15T10:30:45")]
    public void Constructor_VariousValidFormats_ShouldParseSuccessfully(string dateString)
    {
        // Act
        var attribute = new SunsetAttribute(dateString);

        // Assert
        Assert.NotEqual(default(DateTime), attribute.SunsetDate);
    }
}
