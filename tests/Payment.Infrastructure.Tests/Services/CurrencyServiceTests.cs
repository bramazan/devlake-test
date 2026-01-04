using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using Moq;
using Payment.Application.Interfaces;
using Payment.Domain.Entities;
using Payment.Infrastructure.Services;
using Xunit;

namespace Payment.Infrastructure.Tests.Services;

public class CurrencyServiceTests : IDisposable
{
    private readonly Mock<IAppDbContext> _mockDbContext;
    private readonly IMemoryCache _cache;
    private readonly Mock<ILogger<CurrencyService>> _mockLogger;
    private readonly CurrencyService _sut;
    private readonly List<Currency> _testCurrencies;

    public CurrencyServiceTests()
    {
        _mockDbContext = new Mock<IAppDbContext>();
        _cache = new MemoryCache(new MemoryCacheOptions());
        _mockLogger = new Mock<ILogger<CurrencyService>>();

        // Setup test currencies
        _testCurrencies = new List<Currency>
        {
            Currency.Create("TRY", "Turkish Lira", "₺", "949", 2),
            Currency.Create("USD", "US Dollar", "$", "840", 2),
            Currency.Create("EUR", "Euro", "€", "978", 2),
            Currency.Create("GBP", "British Pound", "£", "826", 2)
        };

        var queryable = _testCurrencies.AsQueryable();
        var mockDbSet = new Mock<DbSet<Currency>>();
        mockDbSet.As<IQueryable<Currency>>().Setup(m => m.Provider).Returns(queryable.Provider);
        mockDbSet.As<IQueryable<Currency>>().Setup(m => m.Expression).Returns(queryable.Expression);
        mockDbSet.As<IQueryable<Currency>>().Setup(m => m.ElementType).Returns(queryable.ElementType);
        mockDbSet.As<IQueryable<Currency>>().Setup(m => m.GetEnumerator()).Returns(queryable.GetEnumerator());

        _mockDbContext.Setup(c => c.Currencies).Returns(mockDbSet.Object);

        _sut = new CurrencyService(_mockDbContext.Object, _cache, _mockLogger.Object);
    }

    public void Dispose()
    {
        _cache.Dispose();
    }

    [Theory]
    [InlineData("TRY", "949")]
    [InlineData("USD", "840")]
    [InlineData("EUR", "978")]
    [InlineData("GBP", "826")]
    public void GetNumericCode_ValidAlphaCode_ReturnsNumericCode(string alphaCode, string expectedNumericCode)
    {
        // Act
        var result = _sut.GetNumericCode(alphaCode);

        // Assert
        result.Should().Be(expectedNumericCode);
    }

    [Theory]
    [InlineData("try", "949")]
    [InlineData("usd", "840")]
    [InlineData("Eur", "978")]
    public void GetNumericCode_LowerCaseAlphaCode_ReturnsNumericCode(string alphaCode, string expectedNumericCode)
    {
        // Act
        var result = _sut.GetNumericCode(alphaCode);

        // Assert
        result.Should().Be(expectedNumericCode);
    }

    [Theory]
    [InlineData("XYZ")]
    [InlineData("INVALID")]
    [InlineData("")]
    [InlineData(null)]
    public void GetNumericCode_InvalidAlphaCode_ReturnsNull(string? alphaCode)
    {
        // Act
        var result = _sut.GetNumericCode(alphaCode!);

        // Assert
        result.Should().BeNull();
    }

    [Theory]
    [InlineData("949", "TRY")]
    [InlineData("840", "USD")]
    [InlineData("978", "EUR")]
    [InlineData("826", "GBP")]
    public void GetAlphaCode_ValidNumericCode_ReturnsAlphaCode(string numericCode, string expectedAlphaCode)
    {
        // Act
        var result = _sut.GetAlphaCode(numericCode);

        // Assert
        result.Should().Be(expectedAlphaCode);
    }

    [Theory]
    [InlineData("999")]
    [InlineData("000")]
    [InlineData("")]
    [InlineData(null)]
    public void GetAlphaCode_InvalidNumericCode_ReturnsNull(string? numericCode)
    {
        // Act
        var result = _sut.GetAlphaCode(numericCode!);

        // Assert
        result.Should().BeNull();
    }

    [Theory]
    [InlineData("TRY", true)]
    [InlineData("USD", true)]
    [InlineData("XYZ", false)]
    [InlineData("", false)]
    [InlineData(null, false)]
    public void IsSupported_VariousCodes_ReturnsExpectedResult(string? alphaCode, bool expectedResult)
    {
        // Act
        var result = _sut.IsSupported(alphaCode!);

        // Assert
        result.Should().Be(expectedResult);
    }

    [Fact]
    public void GetCurrency_ValidCode_ReturnsCurrency()
    {
        // Act
        var result = _sut.GetCurrency("TRY");

        // Assert
        result.Should().NotBeNull();
        result!.Code.Should().Be("TRY");
        result.NumericCode.Should().Be("949");
        result.Symbol.Should().Be("₺");
    }

    [Fact]
    public void GetCurrency_InvalidCode_ReturnsNull()
    {
        // Act
        var result = _sut.GetCurrency("XYZ");

        // Assert
        result.Should().BeNull();
    }

    [Fact]
    public void GetActiveCurrencies_ReturnsAllActiveCurrencies()
    {
        // Act
        var result = _sut.GetActiveCurrencies();

        // Assert
        result.Should().HaveCount(4);
        result.Should().OnlyContain(c => c.IsActive);
    }

    [Fact]
    public void GetNumericCode_MultipleCalls_UsesCachedData()
    {
        // Act - call multiple times
        _sut.GetNumericCode("TRY");
        _sut.GetNumericCode("USD");
        _sut.GetNumericCode("EUR");

        // Assert - Currencies property should only be accessed once due to caching
        _mockDbContext.Verify(c => c.Currencies, Times.Once);
    }
}
