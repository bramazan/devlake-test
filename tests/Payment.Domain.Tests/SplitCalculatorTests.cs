using Payment.Domain.Enums;
using Payment.Domain.Services;
using Payment.Domain.ValueObjects;
using Xunit;

namespace Payment.Domain.Tests;

public class SplitCalculatorTests
{
    private readonly SplitCalculator _calculator;

    public SplitCalculatorTests()
    {
        _calculator = new SplitCalculator();
    }

    [Fact]
    public void Calculate_ShouldReturnCorrectSplit_WithSingleFixedRule()
    {
        // Arrange
        var rules = new List<SplitRule>
        {
            new SplitRule(SplitRuleType.Fixed, 5.0m, 0, "Platform")
        };
        var amount = 100.0m;

        // Act
        var result = _calculator.Calculate(amount, rules);

        // Assert
        Assert.Equal(5.0m, result.PlatformAmount);
        Assert.Equal(0m, result.SubMerchantAmount);
        Assert.Equal(95.0m, result.RemainingAmount);
    }

    [Fact]
    public void Calculate_ShouldReturnCorrectSplit_WithSinglePercentageRule()
    {
        // Arrange
        var rules = new List<SplitRule>
        {
            new SplitRule(SplitRuleType.Percentage, 0, 10.0m, "Platform")
        };
        var amount = 100.0m;

        // Act
        var result = _calculator.Calculate(amount, rules);

        // Assert
        Assert.Equal(10.0m, result.PlatformAmount);
        Assert.Equal(90.0m, result.RemainingAmount);
    }

    [Fact]
    public void Calculate_ShouldReturnCorrectSplit_WithHybridRule()
    {
        // Arrange
        var rules = new List<SplitRule>
        {
            new SplitRule(SplitRuleType.Hybrid, 5.0m, 10.0m, "Platform")
        };
        var amount = 100.0m;

        // Act
        var result = _calculator.Calculate(amount, rules);

        // Assert
        Assert.Equal(15.0m, result.PlatformAmount);
        Assert.Equal(85.0m, result.RemainingAmount);
    }

    [Fact]
    public void Calculate_ShouldHandleMultipleRules_ForDifferentReceivers()
    {
        // Arrange
        var rules = new List<SplitRule>
        {
            new SplitRule(SplitRuleType.Fixed, 2.0m, 0, "Platform"),
            new SplitRule(SplitRuleType.Percentage, 0, 1.0m, "Platform"),
            new SplitRule(SplitRuleType.Percentage, 0, 5.0m, "Marketplace")
        };
        var amount = 100.0m;

        // Act
        var result = _calculator.Calculate(amount, rules);

        // Assert
        Assert.Equal(3.0m, result.PlatformAmount);
        Assert.Equal(5.0m, result.SubMerchantAmount);
        Assert.Equal(92.0m, result.RemainingAmount);
    }

    [Fact]
    public void Calculate_ShouldCapAtAmount()
    {
        // Arrange
        var rules = new List<SplitRule>
        {
            new SplitRule(SplitRuleType.Fixed, 200.0m, 0, "Platform")
        };
        var amount = 100.0m;

        // Act
        var result = _calculator.Calculate(amount, rules);

        // Assert
        Assert.Equal(100.0m, result.PlatformAmount);
        Assert.Equal(0m, result.RemainingAmount);
    }
}
