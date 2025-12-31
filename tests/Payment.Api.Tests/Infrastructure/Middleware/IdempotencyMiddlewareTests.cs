using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Moq;
using Payment.Api.Infrastructure.Middleware;
using StackExchange.Redis;
using Xunit;

namespace Payment.Api.Tests.Infrastructure.Middleware;

public class IdempotencyMiddlewareTests
{
    private readonly Mock<IConnectionMultiplexer> _mockRedis;
    private readonly Mock<IDatabase> _mockDatabase;
    private readonly Mock<ILogger<IdempotencyMiddleware>> _mockLogger;
    private readonly DefaultHttpContext _httpContext;

    public IdempotencyMiddlewareTests()
    {
        _mockRedis = new Mock<IConnectionMultiplexer>();
        _mockDatabase = new Mock<IDatabase>();
        _mockLogger = new Mock<ILogger<IdempotencyMiddleware>>();
        _httpContext = new DefaultHttpContext();
        
        _mockRedis.Setup(r => r.GetDatabase(It.IsAny<int>(), It.IsAny<object>()))
            .Returns(_mockDatabase.Object);
        
        // Use a memory stream that supports seeking for the response body
        _httpContext.Response.Body = new MemoryStream();
        _httpContext.Response.Body.Position = 0;
    }

    [Fact]
    public async Task InvokeAsync_NonPostOrPatchRequest_ShouldCallNext()
    {
        // Arrange
        _httpContext.Request.Method = HttpMethods.Get;
        var nextClicked = false;
        RequestDelegate next = (ctx) =>
        {
            nextClicked = true;
            return Task.CompletedTask;
        };
        var middleware = new IdempotencyMiddleware(next, _mockRedis.Object, _mockLogger.Object);

        // Act
        await middleware.InvokeAsync(_httpContext);

        // Assert
        Assert.True(nextClicked);
        _mockRedis.Verify(x => x.GetDatabase(It.IsAny<int>(), It.IsAny<object>()), Times.Never);
    }

    [Fact]
    public async Task InvokeAsync_MissingHeader_ShouldReturn400()
    {
        // Arrange
        _httpContext.Request.Method = HttpMethods.Post;
        RequestDelegate next = (ctx) => Task.CompletedTask;
        var middleware = new IdempotencyMiddleware(next, _mockRedis.Object, _mockLogger.Object);

        // Act
        await middleware.InvokeAsync(_httpContext);

        // Assert
        Assert.Equal(StatusCodes.Status400BadRequest, _httpContext.Response.StatusCode);
    }

    [Fact]
    public async Task InvokeAsync_NewKey_ShouldProcessAndCache()
    {
        // Arrange
        var key = Guid.NewGuid().ToString();
        _httpContext.Request.Method = HttpMethods.Post;
        _httpContext.Request.Headers["X-Idempotency-Key"] = key;

        // StringGetAsync returns null (key doesn't exist)
        _mockDatabase.Setup(x => x.StringGetAsync(It.IsAny<RedisKey>(), It.IsAny<CommandFlags>()))
            .ReturnsAsync(RedisValue.Null);
        
        // Default behavior: all StringSetAsync overloads return true
        _mockDatabase.SetReturnsDefault<Task<bool>>(Task.FromResult(true));

        RequestDelegate next = async (ctx) =>
        {
             ctx.Response.StatusCode = 200;
             await ctx.Response.WriteAsync("{\"id\":1}");
        };
        
        var middleware = new IdempotencyMiddleware(next, _mockRedis.Object, _mockLogger.Object);

        // Act
        await middleware.InvokeAsync(_httpContext);

        // Assert
        Assert.Equal(200, _httpContext.Response.StatusCode);
    }

    [Fact]
    public async Task InvokeAsync_ProcessingKey_ShouldReturn409()
    {
        // Arrange
        var key = Guid.NewGuid().ToString();
        _httpContext.Request.Method = HttpMethods.Post;
        _httpContext.Request.Headers["X-Idempotency-Key"] = key;

        var processingRecord = JsonSerializer.Serialize(new IdempotencyRecord { Status = "PROCESSING" });
        
        _mockDatabase.Setup(x => x.StringGetAsync(It.IsAny<RedisKey>(), It.IsAny<CommandFlags>()))
            .ReturnsAsync(processingRecord);

        RequestDelegate next = (ctx) => Task.CompletedTask;
        var middleware = new IdempotencyMiddleware(next, _mockRedis.Object, _mockLogger.Object);

        // Act
        await middleware.InvokeAsync(_httpContext);

        // Assert
        Assert.Equal(StatusCodes.Status409Conflict, _httpContext.Response.StatusCode);
    }
}
