using Payment.Domain.Entities;
using Payment.Domain.ValueObjects;

namespace Payment.Domain.Interfaces;

public record SplitResult(decimal PlatformAmount, decimal SubMerchantAmount, decimal RemainingAmount);

public interface ISplitCalculator
{
    SplitResult Calculate(decimal transactionAmount, IEnumerable<SplitRule> rules);
    SplitResult CalculateRefund(decimal refundAmount, decimal originalTransactionAmount, SplitResult originalSplit);
}
