using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Moq;
using Payment.Application.Interfaces;
using Payment.Domain.Interfaces;
using Payment.Infrastructure.Services.Monitoring;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace Payment.Infrastructure.Tests.Services.Monitoring;

public class SlaServiceTests
{
    private readonly Mock<IMetricsCollector> _metricsCollectorMock;
    private readonly Mock<ILogger<SlaService>> _loggerMock;
    private readonly SlaOptions _options;
    private readonly SlaService _slaService;

    public SlaServiceTests()
    {
        _metricsCollectorMock = new Mock<IMetricsCollector>();
        _loggerMock = new Mock<ILogger<SlaService>>();
        _options = new SlaOptions { MaxErrorRateThreshold = 0.05, MaxLatencyP99ThresholdMs = 3000 };

        var optionsWrapper = new OptionsWrapper<SlaOptions>(_options);

        _slaService = new SlaService(
            _metricsCollectorMock.Object,
            optionsWrapper,
            _loggerMock.Object);
    }

    [Fact]
    public async Task CheckSlaAsync_ShouldLogCritical_WhenErrorRateExceeded()
    {
        // Arrange
        // Mock health response: 10 success, 2 failures -> rate = 2/12 = 16% > 5%
        _metricsCollectorMock.Setup(x => x.GetHealthAsync(It.IsAny<string>()))
            .ReturnsAsync(new ConnectorHealth(0.83, 12)); // 83% success = 17% fail

        _metricsCollectorMock.Setup(x => x.GetLatencyDistributionAsync(It.IsAny<string>()))
            .ReturnsAsync(new Dictionary<string, long>());

        // Act
        await _slaService.CheckSlaAsync(CancellationToken.None);

        // Assert
        // Verify LogCritical was called
        _loggerMock.Verify(
            x => x.Log(
                LogLevel.Critical,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => v.ToString().Contains("SLA Breach: High Error Rate")),
                It.IsAny<Exception>(),
                It.IsAny<Func<It.IsAnyType, Exception, string>>()),
            Times.AtLeastOnce);
    }

    [Fact]
    public async Task CheckSlaAsync_ShouldLogWarning_WhenP99LatencyExceeded()
    {
        // Arrange
        // Healthy error rate
        _metricsCollectorMock.Setup(x => x.GetHealthAsync(It.IsAny<string>()))
            .ReturnsAsync(new ConnectorHealth(1.0, 100));

        // High Latency: 99 items in 1000+ bucket
        var distribution = new Dictionary<string, long>
        {
            { "0-100", 1 },
            { "1000+", 99 } // P99 is definitely here
        };

        _metricsCollectorMock.Setup(x => x.GetLatencyDistributionAsync(It.IsAny<string>()))
            .ReturnsAsync(distribution);

        // Act
        await _slaService.CheckSlaAsync(CancellationToken.None);

        // Assert
        // Verify LogWarning was called
        _loggerMock.Verify(
             x => x.Log(
                 LogLevel.Warning,
                 It.IsAny<EventId>(),
                 It.Is<It.IsAnyType>((v, t) => v.ToString().Contains("SLA Warning: P99 Latency")),
                 It.IsAny<Exception>(),
                 It.IsAny<Func<It.IsAnyType, Exception, string>>()),
             Times.AtLeastOnce);
    }
}
