using Moq;
using Xunit;
using Payment.Application.Interfaces;
using Payment.Domain.Interfaces;
using Payment.Infrastructure.Routing;
using Payment.Contract.Common;

namespace Payment.Infrastructure.Tests.Routing;

public class PaymentRouterPerformanceTests
{
    private readonly Mock<IMetricsCollector> _mockMetrics;
    private readonly Mock<IRoutingStrategy> _mockStrategy;
    private readonly PaymentRouter _router;

    public PaymentRouterPerformanceTests()
    {
        _mockMetrics = new Mock<IMetricsCollector>();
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
            
        _mockMetrics.Setup(x => x.GetHealthAsync("HealthyConn"))
            .ReturnsAsync(new ConnectorHealth(0.9, 100)); // 90%
            
        _mockMetrics.Setup(x => x.GetHealthAsync("UnhealthyConn"))
            .ReturnsAsync(new ConnectorHealth(0.5, 100)); // 50%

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
    public async Task GetRoutesAsync_ShouldReturnAllUsers_IfAllUnhealthy()
    {
         // Arrange
        _mockStrategy.Setup(x => x.CanHandleAsync(It.IsAny<string>(), It.IsAny<decimal>(), It.IsAny<string>(), default))
            .ReturnsAsync(true);
            
        _mockStrategy.Setup(x => x.ExecuteAsync(It.IsAny<string>(), It.IsAny<decimal>(), It.IsAny<string>(), default))
            .ReturnsAsync(Result<IEnumerable<string>>.Success(new[] { "Unhealthy1", "Unhealthy2" }));
            
        _mockMetrics.Setup(x => x.GetHealthAsync(It.IsAny<string>()))
            .ReturnsAsync(new ConnectorHealth(0.5, 100)); // Everyone unhealthy

        // Act
        var result = await _router.GetRoutesAsync("123456", 100);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(2, result.Value.Count());
    }
}
