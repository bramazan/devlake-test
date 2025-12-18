using Moq;
using Payment.Domain.Interfaces;
using Payment.Infrastructure.Services.Monitoring;
using Xunit;

namespace Payment.Infrastructure.Tests.Services.Monitoring;

public class ConnectorMetricsServiceTests
{
    private readonly ConnectorMetricsService _sut;
    private readonly Mock<IMetricsCollector> _metricsMock;

    public ConnectorMetricsServiceTests()
    {
        _metricsMock = new Mock<IMetricsCollector>();
        _sut = new ConnectorMetricsService(_metricsMock.Object);
    }

    [Fact]
    public void UpdateCircuitState_ShouldUpdateState_WhenCalled()
    {
        // Arrange
        var bankCode = "test-bank";
        
        // Act
        _sut.UpdateCircuitState(bankCode, "Open");
        
        // Assert
        var summary = _sut.GetSummary(bankCode);
        Assert.Equal("Open", summary.State);
        Assert.True((DateTime.UtcNow - summary.LastStateChange).TotalSeconds < 1);
    }

    [Fact]
    public void RecordTransaction_ShouldIncrementCounters_WhenSuccess()
    {
        // Arrange
        var bankCode = "test-bank-2";
        
        // Act
        _sut.RecordTransaction(bankCode, isSuccess: true, latencyMs: 100);
        _sut.RecordTransaction(bankCode, isSuccess: true, latencyMs: 200);
        
        // Assert
        var summary = _sut.GetSummary(bankCode);
        Assert.Equal(2, summary.SuccessCount);
        Assert.Equal(0, summary.FailureCount);
        Assert.Equal(150, summary.AverageLatencyMs);

        // Verify Redis call
        _metricsMock.Verify(x => x.RecordTransactionAsync(bankCode, true, 100), Times.Once);
        _metricsMock.Verify(x => x.RecordTransactionAsync(bankCode, true, 200), Times.Once);
    }

    [Fact]
    public void RecordTransaction_ShouldIncrementFailure_WhenFailed()
    {
        // Arrange
        var bankCode = "test-bank-3";
        
        // Act
        _sut.RecordTransaction(bankCode, isSuccess: false, latencyMs: 50);
        
        // Assert
        var summary = _sut.GetSummary(bankCode);
        Assert.Equal(0, summary.SuccessCount);
        Assert.Equal(1, summary.FailureCount);
        Assert.Equal(0, summary.AverageLatencyMs);

        // Verify Redis call
        _metricsMock.Verify(x => x.RecordTransactionAsync(bankCode, false, 50), Times.Once);
    }
}
