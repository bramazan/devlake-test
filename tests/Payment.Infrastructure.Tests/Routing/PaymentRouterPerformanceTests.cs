using Moq;
using Xunit;
using Payment.Application.Interfaces;
using Payment.Application.Models;
using Payment.Domain.Interfaces;
using Payment.Infrastructure.Routing;
using Payment.Contract.Common;

namespace Payment.Infrastructure.Tests.Routing;

public class PaymentRouterPerformanceTests
{
    private readonly Mock<IConnectorMetricsService> _mockMetrics;
    private readonly Mock<IRoutingStrategy> _mockStrategy;
    private readonly PaymentRouter _router;

    public PaymentRouterPerformanceTests()
    {
        _mockMetrics = new Mock<IConnectorMetricsService>();
        _mockStrategy = new Mock<IRoutingStrategy>();
        
        _mockStrategy.Setup(x => x.Priority).Returns(1); // Low priority
        
        _router = new PaymentRouter(new[] { _mockStrategy.Object }, _mockMetrics.Object);
    }

    [Fact]
    public async Task GetRoutesAsync_ShouldFilterUnhealthyConnectors()
    {
        // Arrange
        _mockStrategy.Setup(x => x.CanHandleAsync(It.IsAny<string>(), It.IsAny<decimal>(), It.IsAny<string>(), default))
            .ReturnsAsync(true);
            
        _mockStrategy.Setup(x => x.ExecuteAsync(It.IsAny<string>(), It.IsAny<decimal>(), It.IsAny<string>(), default))
            .ReturnsAsync(Result<IEnumerable<string>>.Success(new[] { "HealthyConn", "UnhealthyConn" }));
            
        _mockMetrics.Setup(x => x.GetSummary("HealthyConn"))
            .Returns(new ConnectorHealthSummary { BankCode = "HealthyConn", State = "Closed" }); // Closed = Healthy
            
        _mockMetrics.Setup(x => x.GetSummary("UnhealthyConn"))
            .Returns(new ConnectorHealthSummary { BankCode = "UnhealthyConn", State = "Open" }); // Open = Unhealthy

        // Act
        var result = await _router.GetRoutesAsync("123456", 100);

        // Assert
        Assert.True(result.IsSuccess);
        var routes = result.Value.ToList();
        Assert.Single(routes);
        Assert.Contains("HealthyConn", routes);
        Assert.DoesNotContain("UnhealthyConn", routes);
    }

    [Fact]
    public async Task GetRoutesAsync_ShouldFail_IfAllUnhealthy()
    {
         // Arrange
        _mockStrategy.Setup(x => x.CanHandleAsync(It.IsAny<string>(), It.IsAny<decimal>(), It.IsAny<string>(), default))
            .ReturnsAsync(true);
            
        _mockStrategy.Setup(x => x.ExecuteAsync(It.IsAny<string>(), It.IsAny<decimal>(), It.IsAny<string>(), default))
            .ReturnsAsync(Result<IEnumerable<string>>.Success(new[] { "Unhealthy1", "Unhealthy2" }));
            
        _mockMetrics.Setup(x => x.GetSummary(It.IsAny<string>()))
            .Returns(new ConnectorHealthSummary { State = "Open" }); // All Open

        // Act
        var result = await _router.GetRoutesAsync("123456", 100);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal("Routing.AllUnhealthy", result.ErrorCode);
    }
}
