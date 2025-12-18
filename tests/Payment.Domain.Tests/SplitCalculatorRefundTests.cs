using Payment.Domain.Interfaces;
using Payment.Domain.Services;
using Xunit;

namespace Payment.Domain.Tests;

public class SplitCalculatorRefundTests
{
    private readonly SplitCalculator _calculator;

    public SplitCalculatorRefundTests()
    {
        _calculator = new SplitCalculator();
    }

    [Fact]
    public void CalculateRefund_ShouldReturnZeroes_WhenOriginalAmountIsZero()
    {
        var originalSplit = new SplitResult(0, 0, 0);
        var result = _calculator.CalculateRefund(50, 0, originalSplit);
        
        Assert.Equal(0, result.PlatformAmount);
        Assert.Equal(0, result.SubMerchantAmount);
        Assert.Equal(0, result.RemainingAmount);
    }

    [Fact]
    public void CalculateRefund_ShouldReturnFullReversal_WhenRefundIsFull()
    {
        // Arrange
        decimal originalAmount = 100.0m;
        var originalSplit = new SplitResult(10.0m, 90.0m, 0); // 10 platform, 90 sub
        decimal refundAmount = 100.0m;

        // Act
        var result = _calculator.CalculateRefund(refundAmount, originalAmount, originalSplit);

        // Assert
        Assert.Equal(10.0m, result.PlatformAmount);
        Assert.Equal(90.0m, result.SubMerchantAmount);
        Assert.Equal(0m, result.RemainingAmount);
    }

    [Fact]
    public void CalculateRefund_ShouldReturnProportionalSplit_WhenRefundIsPartial()
    {
        // Arrange
        decimal originalAmount = 100.0m;
        var originalSplit = new SplitResult(10.0m, 80.0m, 10.0m); // 10 Plat, 80 Sub, 10 Remain
        decimal refundAmount = 50.0m; // 50% refund

        // Act
        var result = _calculator.CalculateRefund(refundAmount, originalAmount, originalSplit);

        // Assert
        // Expect 50% of everything
        Assert.Equal(5.0m, result.PlatformAmount);
        Assert.Equal(40.0m, result.SubMerchantAmount);
        Assert.Equal(5.0m, result.RemainingAmount);
    }

    [Fact]
    public void CalculateRefund_ShouldHandleRoundingCorrectly()
    {
        // Arrange
        decimal originalAmount = 300.0m;
        // 100, 100, 100
        var originalSplit = new SplitResult(100.0m, 100.0m, 100.0m);
        // Refund 100.0 (1/3)
        // 100/300 = 0.333333...
        // 100 * 0.3333 = 33.33
        // Sum = 99.99
        // Remaining should pick up the penny -> 33.34
        decimal refundAmount = 100.0m;

        // Act
        var result = _calculator.CalculateRefund(refundAmount, originalAmount, originalSplit);

        // Assert
        Assert.Equal(33.33m, result.PlatformAmount);
        Assert.Equal(33.33m, result.SubMerchantAmount);
        // Last one gets the remainder to ensure Total Refund is 100.00
        Assert.Equal(33.34m, result.RemainingAmount);
        
        Assert.Equal(100.0m, result.PlatformAmount + result.SubMerchantAmount + result.RemainingAmount);
    }
}
