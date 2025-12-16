using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using Payment.Api.Infrastructure;
using Payment.Contract.Common;
using Payment.Domain.Exceptions;
using System.Text.Json;
using Xunit;

namespace Payment.Api.Tests.Infrastructure;

public class GlobalExceptionHandlerTests
{
    private readonly Mock<ILogger<GlobalExceptionHandler>> _loggerMock;
    private readonly GlobalExceptionHandler _handler;

    public GlobalExceptionHandlerTests()
    {
        _loggerMock = new Mock<ILogger<GlobalExceptionHandler>>();
        _handler = new GlobalExceptionHandler(_loggerMock.Object);
    }

    [Fact]
    public async Task TryHandleAsync_ShouldReturn400_WhenValidationExceptionOccurs()
    {
        // Arrange
        var context = new DefaultHttpContext();
        context.Response.Body = new MemoryStream();
        
        var validationErrors = new[] { new PaymentFieldError("amount", "Invalid amount") };
        var exception = new ValidationException("Validation failed", validationErrors);

        // Act
        var result = await _handler.TryHandleAsync(context, exception, CancellationToken.None);

        // Assert
        Assert.True(result);
        Assert.Equal(400, context.Response.StatusCode);

        context.Response.Body.Seek(0, SeekOrigin.Begin);
        var response = await JsonSerializer.DeserializeAsync<PaymentErrorResponse>(context.Response.Body);
        
        Assert.NotNull(response);
        Assert.Equal("VALIDATION_ERROR", response.Code);
        Assert.Equal("Validation Failed", response.Title);
        Assert.Single(response.Errors!);
        Assert.Equal("amount", response.Errors!.First().Field);
    }

    [Fact]
    public async Task TryHandleAsync_ShouldReturn404_WhenNotFoundExceptionOccurs()
    {
        // Arrange
        var context = new DefaultHttpContext();
        context.Response.Body = new MemoryStream();
        var exception = new NotFoundException("User not found");

        // Act
        await _handler.TryHandleAsync(context, exception, CancellationToken.None);

        // Assert
        Assert.Equal(404, context.Response.StatusCode);
        
        context.Response.Body.Seek(0, SeekOrigin.Begin);
        var response = await JsonSerializer.DeserializeAsync<PaymentErrorResponse>(context.Response.Body);
        
        Assert.NotNull(response);
        Assert.Equal("RESOURCE_NOT_FOUND", response.Code);
    }

    [Fact]
    public async Task TryHandleAsync_ShouldReturn500_WhenGenericExceptionOccurs()
    {
        // Arrange
        var context = new DefaultHttpContext();
        context.Response.Body = new MemoryStream();
        var exception = new Exception("Something went wrong");

        // Act
        await _handler.TryHandleAsync(context, exception, CancellationToken.None);

        // Assert
        Assert.Equal(500, context.Response.StatusCode);

        context.Response.Body.Seek(0, SeekOrigin.Begin);
        var response = await JsonSerializer.DeserializeAsync<PaymentErrorResponse>(context.Response.Body);
        
        Assert.NotNull(response);
        Assert.Equal("INTERNAL_ERROR", response.Code);
        Assert.Equal("SYSTEM_ERROR", response.Type);
    }

    [Fact]
    public async Task TryHandleAsync_ShouldIncludeTraceId()
    {
        // Arrange
        var context = new DefaultHttpContext();
        context.Response.Body = new MemoryStream();
        var exception = new Exception("Error");

        // Act
        await _handler.TryHandleAsync(context, exception, CancellationToken.None);

        // Assert
        context.Response.Body.Seek(0, SeekOrigin.Begin);
        var response = await JsonSerializer.DeserializeAsync<PaymentErrorResponse>(context.Response.Body);
        
        Assert.NotNull(response);
        Assert.False(string.IsNullOrEmpty(response.TraceId));
        Assert.Equal(context.TraceIdentifier, response.TraceId);
    }
}
