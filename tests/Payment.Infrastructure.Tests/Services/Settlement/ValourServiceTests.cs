using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Moq;
using Payment.Infrastructure.Services.Settlement;
using Xunit;

namespace Payment.Infrastructure.Tests.Services.Settlement;

/// <summary>
/// Unit tests for ValourService.
/// </summary>
public class ValourServiceTests
{
    private readonly Mock<ILogger<ValourService>> _loggerMock;
    private readonly SettlementOptions _options;
    private readonly ValourService _service;

    public ValourServiceTests()
    {
        _loggerMock = new Mock<ILogger<ValourService>>();
        _options = new SettlementOptions
        {
            DefaultValourDays = 1,
            ExcludeWeekends = true,
            ExcludeHolidays = true,
            AnnualHolidays = new List<string> { "01-01", "05-01" },
            SpecificHolidays = new List<string>()
        };

        _service = new ValourService(
            Options.Create(_options),
            _loggerMock.Object);
    }

    [Fact]
    public void CalculateSettlementDate_WithT1_ReturnsNextBusinessDay()
    {
        // Arrange
        var transactionDate = new DateOnly(2025, 12, 15); // Monday

        // Act
        var result = _service.CalculateSettlementDate(transactionDate);

        // Assert
        Assert.Equal(new DateOnly(2025, 12, 16), result); // Tuesday (T+1)
    }

    [Fact]
    public void CalculateSettlementDate_OnFriday_SkipsWeekend()
    {
        // Arrange
        var transactionDate = new DateOnly(2025, 12, 19); // Friday

        // Act
        var result = _service.CalculateSettlementDate(transactionDate);

        // Assert
        Assert.Equal(new DateOnly(2025, 12, 22), result); // Monday (skips weekend)
    }

    [Fact]
    public void CalculateSettlementDate_BeforeHoliday_SkipsHoliday()
    {
        // Arrange - Transaction on Dec 31, holiday on Jan 1
        var transactionDate = new DateOnly(2025, 12, 31); // Wednesday

        // Act
        var result = _service.CalculateSettlementDate(transactionDate);

        // Assert - Should be Jan 2 (skips Jan 1 holiday)
        Assert.Equal(new DateOnly(2026, 1, 2), result);
    }

    [Fact]
    public void IsBusinessDay_OnWeekday_ReturnsTrue()
    {
        // Arrange
        var date = new DateOnly(2025, 12, 15); // Monday

        // Act
        var result = _service.IsBusinessDay(date);

        // Assert
        Assert.True(result);
    }

    [Fact]
    public void IsBusinessDay_OnSaturday_ReturnsFalse()
    {
        // Arrange
        var date = new DateOnly(2025, 12, 20); // Saturday

        // Act
        var result = _service.IsBusinessDay(date);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public void IsBusinessDay_OnHoliday_ReturnsFalse()
    {
        // Arrange
        var date = new DateOnly(2025, 1, 1); // New Year's Day (in annual holidays)

        // Act
        var result = _service.IsBusinessDay(date);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public void GetNextBusinessDay_FromFriday_ReturnsMonday()
    {
        // Arrange
        var date = new DateOnly(2025, 12, 19); // Friday

        // Act
        var result = _service.GetNextBusinessDay(date);

        // Assert
        Assert.Equal(new DateOnly(2025, 12, 22), result); // Monday
    }

    [Fact]
    public void CalculateSettlementDate_WithT2_ReturnsTwoBusinessDaysLater()
    {
        // Arrange
        var options = new SettlementOptions
        {
            DefaultValourDays = 2,
            ExcludeWeekends = true,
            ExcludeHolidays = false
        };
        var service = new ValourService(Options.Create(options), _loggerMock.Object);
        var transactionDate = new DateOnly(2025, 12, 15); // Monday

        // Act
        var result = service.CalculateSettlementDate(transactionDate);

        // Assert
        Assert.Equal(new DateOnly(2025, 12, 17), result); // Wednesday (T+2)
    }
}
