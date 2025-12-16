using Moq;
using Xunit;
using Payment.Domain.Interfaces;
using Payment.Domain.Models;
using Payment.Infrastructure.Connectors.Decorators;

namespace Payment.Infrastructure.Tests.Connectors;

public class MetricCollectingConnectorDecoratorTests
{
    private readonly Mock<IPaymentConnector> _mockInner;
    private readonly Mock<IMetricsCollector> _mockMetrics;
    private readonly MetricCollectingConnectorDecorator _decorator;

    public MetricCollectingConnectorDecoratorTests()
    {
        _mockInner = new Mock<IPaymentConnector>();
        _mockMetrics = new Mock<IMetricsCollector>();
        
        _mockInner.Setup(x => x.ConnectorName).Returns("TestConnector");
        
        _decorator = new MetricCollectingConnectorDecorator(_mockInner.Object, _mockMetrics.Object);
    }

    [Fact]
    public async Task ProcessPaymentAsync_ShouldRecordMetrics_OnSuccess()
    {
        // Arrange
        var request = new PaymentRouterData<PaymentRequest, PaymentResponse> 
        { 
            Request = new PaymentRequest()
        };
        
        _mockInner.Setup(x => x.ProcessPaymentAsync(It.IsAny<PaymentRouterData<PaymentRequest, PaymentResponse>>(), default))
            .ReturnsAsync(new PaymentRouterData<PaymentRequest, PaymentResponse> 
            { 
                Request = request.Request,
                Response = new PaymentResponse { IsSuccess = true }
            });

        // Act
        await _decorator.ProcessPaymentAsync(request);

        // Assert
        _mockMetrics.Verify(x => x.RecordTransactionAsync("TestConnector", true, It.IsAny<long>()), Times.Once);
    }

    [Fact]
    public async Task ProcessPaymentAsync_ShouldRecordMetrics_OnFailure()
    {
        // Arrange
        var request = new PaymentRouterData<PaymentRequest, PaymentResponse> 
        { 
            Request = new PaymentRequest()
        };
        
        _mockInner.Setup(x => x.ProcessPaymentAsync(It.IsAny<PaymentRouterData<PaymentRequest, PaymentResponse>>(), default))
            .ReturnsAsync(new PaymentRouterData<PaymentRequest, PaymentResponse> 
            { 
                Request = request.Request,
                Response = new PaymentResponse { IsSuccess = false }
            });

        // Act
        await _decorator.ProcessPaymentAsync(request);

        // Assert
        _mockMetrics.Verify(x => x.RecordTransactionAsync("TestConnector", false, It.IsAny<long>()), Times.Once);
    }
}
