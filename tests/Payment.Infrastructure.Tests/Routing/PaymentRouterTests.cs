using Moq;
using Xunit;
using Payment.Application.Interfaces;
using Payment.Infrastructure.Routing;
using Payment.Infrastructure.Routing.Strategies;
using Payment.Contract.Common;

namespace Payment.Infrastructure.Tests.Routing;

public class PaymentRouterTests
{
    private readonly Mock<IBinService> _mockBinService;
    private readonly BinRoutingStrategy _binStrategy;
    private readonly PaymentRouter _router;

    public PaymentRouterTests()
    {
        _mockBinService = new Mock<IBinService>();
        _binStrategy = new BinRoutingStrategy(_mockBinService.Object);
        _router = new PaymentRouter(new[] { _binStrategy });
    }

    [Fact]
    public async Task GetConnectorCodeAsync_ReturnsConnector_WhenBinIsMapped()
    {
        // Arrange
        var binCode = "004600"; // Akbank
        var binResult = new BinDto { BankCode = "0046" }; // 0046 -> AKBANK in strategy
        _mockBinService.Setup(x => x.GetBinInfoAsync(binCode, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<BinDto>.Success(binResult));

        // Act
        var result = await _router.GetConnectorCodeAsync(binCode);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal("AKBANK", result.Value);
    }

    [Fact]
    public async Task GetConnectorCodeAsync_ReturnsFailure_WhenBinNotFound()
    {
        // Arrange
        var binCode = "999999";
        _mockBinService.Setup(x => x.GetBinInfoAsync(binCode, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<BinDto>.Failure("Not found"));

        // Act
        var result = await _router.GetConnectorCodeAsync(binCode);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal("Routing.NoRoute", result.ErrorCode); 
    }
}
