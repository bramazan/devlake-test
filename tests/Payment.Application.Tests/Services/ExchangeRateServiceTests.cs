using Payment.Application.Interfaces;
using Payment.Contract.Common;
using Payment.Infrastructure.Services;
using Xunit;

namespace Payment.Application.Tests.Services;

public class ExchangeRateServiceTests
{
    private readonly IExchangeRateService _service;

    public ExchangeRateServiceTests()
    {
        _service = new ExchangeRateService();
    }

    [Theory]
    [InlineData("TRY", "TRY", 1.0)]
    [InlineData("USD", "USD", 1.0)]
    [InlineData("EUR", "EUR", 1.0)]
    public async Task GetExchangeRateAsync_SameCurrency_ReturnsOne(string from, string to, decimal expected)
    {
        // Act
        var result = await _service.GetExchangeRateAsync(from, to);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(expected, result.Value);
    }

    [Theory]
    [InlineData("USD", "TRY")]
    [InlineData("EUR", "TRY")]
    [InlineData("TRY", "USD")]
    [InlineData("TRY", "EUR")]
    [InlineData("USD", "EUR")]
    public async Task GetExchangeRateAsync_ValidCurrencyPairs_ReturnsPositiveRate(string from, string to)
    {
        // Act
        var result = await _service.GetExchangeRateAsync(from, to);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.True(result.Value > 0);
    }

    [Theory]
    [InlineData("GBP", "TRY")]
    [InlineData("TRY", "JPY")]
    [InlineData("XXX", "YYY")]
    public async Task GetExchangeRateAsync_UnsupportedCurrency_ReturnsFailure(string from, string to)
    {
        // Act
        var result = await _service.GetExchangeRateAsync(from, to);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal("ExchangeRate.NotSupported", result.ErrorCode);
        Assert.Contains("not supported", result.Error);
    }

    [Theory]
    [InlineData(100.0, "TRY", "TRY", 100.0)]
    [InlineData(100.0, "USD", "USD", 100.0)]
    public async Task ConvertAsync_SameCurrency_ReturnsOriginalAmount(
        decimal amount, string from, string to, decimal expected)
    {
        // Act
        var result = await _service.ConvertAsync(amount, from, to);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(expected, result.Value);
    }

    [Theory]
    [InlineData(100.0, "USD", "TRY")]
    [InlineData(50.0, "EUR", "TRY")]
    [InlineData(1000.0, "TRY", "USD")]
    public async Task ConvertAsync_ValidConversion_ReturnsPositiveAmount(
        decimal amount, string from, string to)
    {
        // Act
        var result = await _service.ConvertAsync(amount, from, to);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.True(result.Value > 0);
    }

    [Fact]
    public async Task ConvertAsync_UnsupportedCurrency_ReturnsFailure()
    {
        // Act
        var result = await _service.ConvertAsync(100m, "GBP", "TRY");

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal("ExchangeRate.NotSupported", result.ErrorCode);
    }

    [Fact]
    public async Task ConvertAsync_RoundsProperly()
    {
        // Act - Convert an amount that would result in many decimal places
        var result = await _service.ConvertAsync(100.123456789m, "TRY", "TRY");

        // Assert
        Assert.True(result.IsSuccess);
        // Should be rounded to 4 decimal places
        Assert.Equal(100.1235m, result.Value);
    }

    [Theory]
    [InlineData("TRY")]
    [InlineData("USD")]
    [InlineData("EUR")]
    public async Task GetExchangeRateAsync_SupportedCurrencies_AreAvailable(string currency)
    {
        // Act & Assert - Should not fail with supported currencies
        var result = await _service.GetExchangeRateAsync(currency, "TRY");
        Assert.True(result.IsSuccess);
    }
}
