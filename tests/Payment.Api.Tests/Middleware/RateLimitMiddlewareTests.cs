using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Moq;
using Payment.Api.Infrastructure.Middleware;
using Payment.Application.Interfaces;
using Payment.Application.Options;
using System.Security.Claims;
using System.Text.Json;
using Xunit;

namespace Payment.Api.Tests.Middleware;

public class RateLimitMiddlewareTests
{
    private readonly Mock<ILogger<RateLimitMiddleware>> _mockLogger;
    private readonly Mock<IRateLimitService> _mockRateLimitService;
    private readonly RateLimitOptions _options;
    private readonly RateLimitMiddleware _middleware;
    private readonly RequestDelegate _next;
    private bool _nextCalled;

    public RateLimitMiddlewareTests()
    {
        _mockLogger = new Mock<ILogger<RateLimitMiddleware>>();
        _mockRateLimitService = new Mock<IRateLimitService>();

        _options = new RateLimitOptions
        {
            Enabled = true
        };

        var optionsMock = new Mock<IOptions<RateLimitOptions>>();
        optionsMock.Setup(o => o.Value).Returns(_options);

        _next = (HttpContext context) =>
        {
            _nextCalled = true;
            return Task.CompletedTask;
        };

        _middleware = new RateLimitMiddleware(_next, _mockLogger.Object, optionsMock.Object);
    }

    [Fact]
    public async Task InvokeAsync_WhenDisabled_ShouldCallNext()
    {
        // Arrange
        _options.Enabled = false;
        var context = CreateHttpContext();
        _nextCalled = false;

        // Act
        await _middleware.InvokeAsync(context, _mockRateLimitService.Object);

        // Assert
        Assert.True(_nextCalled);
    }

    [Fact]
    public async Task InvokeAsync_WhenAllowed_ShouldCallNextAndInjectHeaders()
    {
        // Arrange
        var context = CreateHttpContext();
        _nextCalled = false;

        var rateLimitResult = new RateLimitResult
        {
            IsAllowed = true,
            Limit = 500,
            Remaining = 450,
            ResetTime = DateTimeOffset.UtcNow.AddMinutes(1),
            RetryAfterSeconds = 0
        };

        _mockRateLimitService
            .Setup(x => x.CheckRateLimitAsync(
                It.IsAny<string>(),
                It.IsAny<string>(),
                It.IsAny<string>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(rateLimitResult);

        // Act
        await _middleware.InvokeAsync(context, _mockRateLimitService.Object);

        // Assert
        Assert.True(_nextCalled);
        Assert.True(context.Response.Headers.ContainsKey("X-RateLimit-Limit"));
        Assert.Equal("500", context.Response.Headers["X-RateLimit-Limit"].ToString());
        Assert.Equal("450", context.Response.Headers["X-RateLimit-Remaining"].ToString());
        Assert.True(context.Response.Headers.ContainsKey("X-RateLimit-Reset"));
    }

    [Fact]
    public async Task InvokeAsync_WhenDenied_ShouldReturn429()
    {
        // Arrange
        var context = CreateHttpContext();
        _nextCalled = false;

        var rateLimitResult = new RateLimitResult
        {
            IsAllowed = false,
            Limit = 500,
            Remaining = 0,
            ResetTime = DateTimeOffset.UtcNow.AddMinutes(1),
            RetryAfterSeconds = 45
        };

        _mockRateLimitService
            .Setup(x => x.CheckRateLimitAsync(
                It.IsAny<string>(),
                It.IsAny<string>(),
                It.IsAny<string>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(rateLimitResult);

        // Act
        await _middleware.InvokeAsync(context, _mockRateLimitService.Object);

        // Assert
        Assert.False(_nextCalled);
        Assert.Equal(StatusCodes.Status429TooManyRequests, context.Response.StatusCode);
        Assert.True(context.Response.Headers.ContainsKey("Retry-After"));
        Assert.Equal("45", context.Response.Headers["Retry-After"].ToString());
        Assert.Equal("application/problem+json", context.Response.ContentType);
    }

    [Fact]
    public async Task InvokeAsync_WhenDenied_ShouldReturnProblemDetails()
    {
        // Arrange
        var context = CreateHttpContext();
        var responseBody = new MemoryStream();
        context.Response.Body = responseBody;

        var rateLimitResult = new RateLimitResult
        {
            IsAllowed = false,
            Limit = 500,
            Remaining = 0,
            ResetTime = DateTimeOffset.UtcNow.AddMinutes(1),
            RetryAfterSeconds = 45
        };

        _mockRateLimitService
            .Setup(x => x.CheckRateLimitAsync(
                It.IsAny<string>(),
                It.IsAny<string>(),
                It.IsAny<string>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(rateLimitResult);

        // Act
        await _middleware.InvokeAsync(context, _mockRateLimitService.Object);

        // Assert
        responseBody.Seek(0, SeekOrigin.Begin);
        var responseText = await new StreamReader(responseBody).ReadToEndAsync();
        var problemDetails = JsonSerializer.Deserialize<JsonElement>(responseText);

        Assert.Equal("RATE_LIMIT_EXCEEDED", problemDetails.GetProperty("type").GetString());
        Assert.Equal("Rate Limit Exceeded", problemDetails.GetProperty("title").GetString());
        Assert.Equal(429, problemDetails.GetProperty("status").GetInt32());
        Assert.Equal(45, problemDetails.GetProperty("retryAfter").GetInt32());
    }

    [Fact]
    public async Task InvokeAsync_ExtractsMerchantIdFromClaims()
    {
        // Arrange
        var merchantId = "merchant_123";
        var context = CreateHttpContext();
        context.User = new ClaimsPrincipal(new ClaimsIdentity(new[]
        {
            new Claim("merchant_id", merchantId)
        }));

        var rateLimitResult = new RateLimitResult
        {
            IsAllowed = true,
            Limit = 500,
            Remaining = 450,
            ResetTime = DateTimeOffset.UtcNow.AddMinutes(1),
            RetryAfterSeconds = 0
        };

        _mockRateLimitService
            .Setup(x => x.CheckRateLimitAsync(
                merchantId,
                It.IsAny<string>(),
                It.IsAny<string>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(rateLimitResult);

        // Act
        await _middleware.InvokeAsync(context, _mockRateLimitService.Object);

        // Assert
        _mockRateLimitService.Verify(
            x => x.CheckRateLimitAsync(
                merchantId,
                It.IsAny<string>(),
                It.IsAny<string>(),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task InvokeAsync_ExtractsIpFromXForwardedFor()
    {
        // Arrange
        var expectedIp = "203.0.113.1";
        var context = CreateHttpContext();
        context.Request.Headers["X-Forwarded-For"] = $"{expectedIp}, 10.0.0.1";

        var rateLimitResult = new RateLimitResult
        {
            IsAllowed = true,
            Limit = 500,
            Remaining = 450,
            ResetTime = DateTimeOffset.UtcNow.AddMinutes(1),
            RetryAfterSeconds = 0
        };

        _mockRateLimitService
            .Setup(x => x.CheckRateLimitAsync(
                It.IsAny<string>(),
                expectedIp,
                It.IsAny<string>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(rateLimitResult);

        // Act
        await _middleware.InvokeAsync(context, _mockRateLimitService.Object);

        // Assert
        _mockRateLimitService.Verify(
            x => x.CheckRateLimitAsync(
                It.IsAny<string>(),
                expectedIp,
                It.IsAny<string>(),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    private static DefaultHttpContext CreateHttpContext()
    {
        var context = new DefaultHttpContext();
        context.Request.Path = "/v1/payments";
        context.Request.Method = "POST";
        context.Response.Body = new MemoryStream();
        return context;
    }
}
