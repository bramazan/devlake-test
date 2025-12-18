using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Moq;
using Payment.Application.Interfaces;
using Payment.Application.Options;
using Payment.Infrastructure.Services;
using Xunit;

namespace Payment.Infrastructure.Tests.Services;

public class RateLimitServiceTests
{
    private readonly Mock<IDistributedCache> _mockDistributedCache;
    private readonly Mock<IMemoryCache> _mockMemoryCache;
    private readonly Mock<ILogger<RateLimitService>> _mockLogger;
    private readonly RateLimitOptions _options;
    private readonly RateLimitService _service;

    public RateLimitServiceTests()
    {
        _mockDistributedCache = new Mock<IDistributedCache>();
        _mockMemoryCache = new Mock<IMemoryCache>();
        _mockLogger = new Mock<ILogger<RateLimitService>>();

        _options = new RateLimitOptions
        {
            Enabled = true,
            MerchantTierLimits = new Dictionary<string, int>
            {
                { "Basic", 100 },
                { "Pro", 500 },
                { "Enterprise", 2000 }
            },
            DefaultIpLimit = 1000,
            BurstMultiplier = 2,
            WhitelistedIps = new List<string> { "127.0.0.1" },
            BlacklistedIps = new List<string> { "192.168.1.100" },
            RedisKeyPrefix = "ratelimit",
            CircuitBreakerFailureThreshold = 3,
            CircuitBreakerDurationSeconds = 30
        };

        var optionsMock = new Mock<IOptions<RateLimitOptions>>();
        optionsMock.Setup(o => o.Value).Returns(_options);

        _mockMemoryCache.Setup(x => x.CreateEntry(It.IsAny<object>()))
            .Returns(Mock.Of<ICacheEntry>);

        _service = new RateLimitService(
            _mockDistributedCache.Object,
            _mockMemoryCache.Object,
            _mockLogger.Object,
            optionsMock.Object);
    }

    [Fact]
    public async Task CheckRateLimitAsync_WhenDisabled_ShouldAllow()
    {
        // Arrange
        _options.Enabled = false;

        // Act
        var result = await _service.CheckRateLimitAsync("merchant1", "192.168.1.1", "/v1/payments");

        // Assert
        Assert.True(result.IsAllowed);
        Assert.Equal(int.MaxValue, result.Limit);
    }

    [Fact]
    public async Task CheckRateLimitAsync_WhitelistedIp_ShouldAllow()
    {
        // Arrange
        var whitelistedIp = "127.0.0.1";

        // Act
        var result = await _service.CheckRateLimitAsync("merchant1", whitelistedIp, "/v1/payments");

        // Assert
        Assert.True(result.IsAllowed);
        Assert.Equal(int.MaxValue, result.Limit);
    }

    [Fact]
    public async Task CheckRateLimitAsync_BlacklistedIp_ShouldDeny()
    {
        // Arrange
        var blacklistedIp = "192.168.1.100";

        // Act
        var result = await _service.CheckRateLimitAsync("merchant1", blacklistedIp, "/v1/payments");

        // Assert
        Assert.False(result.IsAllowed);
        Assert.Equal(0, result.Limit);
        Assert.Equal(60, result.RetryAfterSeconds);
    }

    [Fact]
    public async Task CheckRateLimitAsync_WithinLimit_ShouldAllow()
    {
        // Arrange
        var merchantId = "merchant1";
        var ipAddress = "192.168.1.1";
        var endpoint = "/v1/payments";
        var limit = 500; // Pro tier
        var maxTokens = limit * _options.BurstMultiplier; // 1000

        // Mock Redis to return current tokens (500 remaining)
        var tokenBytes = System.Text.Encoding.UTF8.GetBytes("500");
        _mockDistributedCache
            .Setup(x => x.GetAsync(It.Is<string>(s => s.Contains("merchant")), It.IsAny<CancellationToken>()))
            .ReturnsAsync(tokenBytes);

        _mockDistributedCache
            .Setup(x => x.SetAsync(
                It.IsAny<string>(),
                It.IsAny<byte[]>(),
                It.IsAny<DistributedCacheEntryOptions>(),
                It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        // Act
        var result = await _service.CheckRateLimitAsync(merchantId, ipAddress, endpoint);

        // Assert
        Assert.True(result.IsAllowed);
        Assert.Equal(limit, result.Limit);
        Assert.Equal(499, result.Remaining); // One token consumed
        Assert.Equal(0, result.RetryAfterSeconds);
    }

    [Fact]
    public async Task CheckRateLimitAsync_ExceedsLimit_ShouldDeny()
    {
        // Arrange
        var merchantId = "merchant1";
        var ipAddress = "192.168.1.1";
        var endpoint = "/v1/payments";
        var limit = 500; // Pro tier

        // Mock Redis to return 0 tokens remaining
        var tokenBytes = System.Text.Encoding.UTF8.GetBytes("0");
        _mockDistributedCache
            .Setup(x => x.GetAsync(It.Is<string>(s => s.Contains("merchant")), It.IsAny<CancellationToken>()))
            .ReturnsAsync(tokenBytes);

        // Act
        var result = await _service.CheckRateLimitAsync(merchantId, ipAddress, endpoint);

        // Assert
        Assert.False(result.IsAllowed);
        Assert.Equal(limit, result.Limit);
        Assert.Equal(0, result.Remaining);
        Assert.True(result.RetryAfterSeconds > 0);
    }

    [Fact]
    public async Task CheckRateLimitAsync_FirstRequest_ShouldInitializeTokens()
    {
        // Arrange
        var merchantId = "merchant1";
        var ipAddress = "192.168.1.1";
        var endpoint = "/v1/payments";
        var limit = 500; // Pro tier
        var maxTokens = limit * _options.BurstMultiplier; // 1000

        // Mock Redis to return null (first request)
        _mockDistributedCache
            .Setup(x => x.GetAsync(It.Is<string>(s => s.Contains("merchant")), It.IsAny<CancellationToken>()))
            .ReturnsAsync((byte[]?)null);

        _mockDistributedCache
            .Setup(x => x.SetAsync(
                It.IsAny<string>(),
                It.IsAny<byte[]>(),
                It.IsAny<DistributedCacheEntryOptions>(),
                It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        // Act
        var result = await _service.CheckRateLimitAsync(merchantId, ipAddress, endpoint);

        // Assert
        Assert.True(result.IsAllowed);
        Assert.Equal(limit, result.Limit);
        Assert.Equal(maxTokens - 1, result.Remaining); // Started with maxTokens, consumed 1
    }

    [Fact]
    public async Task IsWhitelistedAsync_WhitelistedIp_ShouldReturnTrue()
    {
        // Arrange
        var whitelistedIp = "127.0.0.1";

        // Act
        var result = await _service.IsWhitelistedAsync(whitelistedIp);

        // Assert
        Assert.True(result);
    }

    [Fact]
    public async Task IsWhitelistedAsync_NonWhitelistedIp_ShouldReturnFalse()
    {
        // Arrange
        var nonWhitelistedIp = "192.168.1.1";

        // Act
        var result = await _service.IsWhitelistedAsync(nonWhitelistedIp);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public async Task IsBlacklistedAsync_BlacklistedIp_ShouldReturnTrue()
    {
        // Arrange
        var blacklistedIp = "192.168.1.100";

        // Act
        var result = await _service.IsBlacklistedAsync(blacklistedIp);

        // Assert
        Assert.True(result);
    }

    [Fact]
    public async Task IsBlacklistedAsync_NonBlacklistedIp_ShouldReturnFalse()
    {
        // Arrange
        var nonBlacklistedIp = "192.168.1.1";

        _mockDistributedCache
            .Setup(x => x.GetAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((byte[]?)null);

        // Act
        var result = await _service.IsBlacklistedAsync(nonBlacklistedIp);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public async Task CheckRateLimitAsync_RedisFailure_ShouldFallbackToMemory()
    {
        // Arrange
        var merchantId = "merchant1";
        var ipAddress = "192.168.1.1";
        var endpoint = "/v1/payments";

        // Mock Redis to throw exception (simulating failure)
        // Mock Redis to throw exception (simulating failure)
        _mockDistributedCache
            .Setup(x => x.GetAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new Exception("Redis connection failed"));

        // Mock memory cache to return tokens
        object cacheValue = 500;
        _mockMemoryCache
            .Setup(x => x.TryGetValue(It.IsAny<object>(), out cacheValue))
            .Returns(false);

        _mockMemoryCache
            .Setup(x => x.CreateEntry(It.IsAny<object>()))
            .Returns(Mock.Of<ICacheEntry>());

        // Act
        var result = await _service.CheckRateLimitAsync(merchantId, ipAddress, endpoint);

        // Assert
        // Should fail open (allow request) when both Redis and memory fail
        Assert.True(result.IsAllowed);
    }
}
