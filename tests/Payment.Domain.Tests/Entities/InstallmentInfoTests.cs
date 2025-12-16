using Payment.Domain.Entities;
using Payment.Domain.Enums;
using Payment.Domain.ValueObjects;
using Xunit;

namespace Payment.Domain.Tests.Entities;

public class InstallmentInfoTests
{
    [Fact]
    public void Calculate_ShouldReturnCorrectAmounts_WhenCommissionIsApplied()
    {
        // Arrange
        var info = new InstallmentInfo("454545", "0064", "IsBank", CardType.Credit, CardAssociation.Visa, false, false);
        
        // Add option: 3 installments, 10% commission
        info.AddInstallmentOption(3, 0, 10);
        var option = info.InstallmentOptions.First();

        var price = new Money(100, "TRY");

        // Act
        var (installmentAmount, totalAmount) = option.Calculate(price);

        // Assert
        // Total = 100 * 1.10 = 110.00
        // Installment = 110 / 3 = 36.666... -> 36.67 (Rounded)
        
        Assert.Equal(110.00m, totalAmount.Amount);
        Assert.Equal(36.67m, installmentAmount.Amount);
        Assert.Equal("TRY", totalAmount.Currency);
    }
}
