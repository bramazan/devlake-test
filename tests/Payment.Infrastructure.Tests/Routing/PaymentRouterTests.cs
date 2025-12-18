using Moq;
using Payment.Application.Interfaces;
using Payment.Application.Models;
using Payment.Contract.Common;
using Payment.Infrastructure.Routing;
using Xunit;

namespace Payment.Infrastructure.Tests.Routing;

public class PaymentRouterTests
{
    private readonly Mock<IRoutingStrategy> _mockStrategyHigh;
    private readonly Mock<IRoutingStrategy> _mockStrategyLow;
    private readonly Mock<IConnectorMetricsService> _mockMetricsService;
    private readonly PaymentRouter _router;

    public PaymentRouterTests()
    {
        _mockStrategyHigh = new Mock<IRoutingStrategy>();
        _mockStrategyLow = new Mock<IRoutingStrategy>();
        _mockMetricsService = new Mock<IConnectorMetricsService>();
        
        _mockStrategyHigh.Setup(s => s.Priority).Returns(100);
        _mockStrategyLow.Setup(s => s.Priority).Returns(10);
        
        // Default healthy
        _mockMetricsService.Setup(m => m.GetSummary(It.IsAny<string>()))
            .Returns(new ConnectorHealthSummary { State = "Closed", SuccessCount = 100 });

        _router = new PaymentRouter(new[] { _mockStrategyLow.Object, _mockStrategyHigh.Object }, _mockMetricsService.Object);
    }

    [Fact]
    public async Task GetRoutesAsync_ShouldUseHighestPriorityStrategy_WhenItCanHandleAndSucceeds()
    {
        // Arrange
        _mockStrategyHigh.Setup(s => s.CanHandleAsync(It.IsAny<string>(), It.IsAny<decimal>(), It.IsAny<string?>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);
        _mockStrategyHigh.Setup(s => s.ExecuteAsync(It.IsAny<string>(), It.IsAny<decimal>(), It.IsAny<string?>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<IEnumerable<string>>.Success(new[] { "BANK-A" }));

        // Act
        var result = await _router.GetRoutesAsync("123456", 100m);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal("BANK-A", result.Value.First());
        _mockStrategyLow.Verify(s => s.ExecuteAsync(It.IsAny<string>(), It.IsAny<decimal>(), It.IsAny<string?>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task GetRoutesAsync_ShouldFallbackToLowPriority_WhenHighPriorityFails()
    {
        // Arrange
        _mockStrategyHigh.Setup(s => s.CanHandleAsync(It.IsAny<string>(), It.IsAny<decimal>(), It.IsAny<string?>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);
        _mockStrategyHigh.Setup(s => s.ExecuteAsync(It.IsAny<string>(), It.IsAny<decimal>(), It.IsAny<string?>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<IEnumerable<string>>.Failure("Fail", "Err", "Err"));

        _mockStrategyLow.Setup(s => s.CanHandleAsync(It.IsAny<string>(), It.IsAny<decimal>(), It.IsAny<string?>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);
        _mockStrategyLow.Setup(s => s.ExecuteAsync(It.IsAny<string>(), It.IsAny<decimal>(), It.IsAny<string?>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<IEnumerable<string>>.Success(new[] { "BANK-B" }));

        // Act
        var result = await _router.GetRoutesAsync("123456", 100m);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal("BANK-B", result.Value.First());
    }

    [Fact]
    public async Task GetRoutesAsync_ShouldReturnFailure_WhenNoStrategyCanHandle()
    {
        // Arrange
        _mockStrategyHigh.Setup(s => s.CanHandleAsync(It.IsAny<string>(), It.IsAny<decimal>(), It.IsAny<string?>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);
        _mockStrategyLow.Setup(s => s.CanHandleAsync(It.IsAny<string>(), It.IsAny<decimal>(), It.IsAny<string?>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        // Act
        var result = await _router.GetRoutesAsync("123456", 100m);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal("Routing.NoRoute", result.ErrorCode);
    }

    [Fact]
    public async Task GetRoutesAsync_ShouldExcludeUnhealthyConnectors()
    {
        // Arrange
        _mockStrategyHigh.Setup(s => s.CanHandleAsync(It.IsAny<string>(), It.IsAny<decimal>(), It.IsAny<string?>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);
        // Strategy returns A and B
        _mockStrategyHigh.Setup(s => s.ExecuteAsync(It.IsAny<string>(), It.IsAny<decimal>(), It.IsAny<string?>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<IEnumerable<string>>.Success(new[] { "BANK-A", "BANK-B" }));

        // A is Healthy (Closed)
        _mockMetricsService.Setup(m => m.GetSummary("BANK-A"))
            .Returns(new ConnectorHealthSummary { State = "Closed" });
        
        // B is Unhealthy (Open)
        _mockMetricsService.Setup(m => m.GetSummary("BANK-B"))
            .Returns(new ConnectorHealthSummary { State = "Open" });

        // Act
        var result = await _router.GetRoutesAsync("123456", 100m);

        // Assert
        Assert.True(result.IsSuccess);
        // Should only contain A
        Assert.Single(result.Value);
        Assert.Contains("BANK-A", result.Value);
        Assert.DoesNotContain("BANK-B", result.Value);
    }
    
    [Fact]
    public async Task GetRoutesAsync_ShouldFail_IfAllConnectorsAreUnhealthy()
    {
        // Arrange
        _mockStrategyHigh.Setup(s => s.CanHandleAsync(It.IsAny<string>(), It.IsAny<decimal>(), It.IsAny<string?>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);
        _mockStrategyHigh.Setup(s => s.ExecuteAsync(It.IsAny<string>(), It.IsAny<decimal>(), It.IsAny<string?>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<IEnumerable<string>>.Success(new[] { "BANK-A" }));

        // A is Unhealthy (Open)
        _mockMetricsService.Setup(m => m.GetSummary("BANK-A"))
            .Returns(new ConnectorHealthSummary { State = "Open" });

        // Act
        var result = await _router.GetRoutesAsync("123456", 100m);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal("Routing.AllUnhealthy", result.ErrorCode);
    }
}
