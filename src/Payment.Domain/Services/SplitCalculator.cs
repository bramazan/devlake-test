using Payment.Domain.Entities;
using Payment.Domain.Enums;
using Payment.Domain.Interfaces;
using Payment.Domain.ValueObjects;

namespace Payment.Domain.Services;

public class SplitCalculator : ISplitCalculator
{
    public SplitResult Calculate(decimal transactionAmount, IEnumerable<SplitRule> rules)
    {
        decimal platformTotal = 0;
        decimal subMerchantTotal = 0;
        decimal currentAmount = transactionAmount;

        foreach (var rule in rules)
        {
            decimal deduction = 0;

            if (rule.Type == SplitRuleType.Fixed)
            {
                deduction = rule.FixedAmount;
            }
            else if (rule.Type == SplitRuleType.Percentage)
            {
                deduction = transactionAmount * (rule.Percentage / 100m);
            }
            else if (rule.Type == SplitRuleType.Hybrid)
            {
                deduction = rule.FixedAmount + (transactionAmount * (rule.Percentage / 100m));
            }

            // Cap deduction at current remaining amount to avoid negative
            if (deduction > currentAmount)
            {
                deduction = currentAmount;
            }

            // Round to 2 decimal places (standard currency)
            deduction = Math.Round(deduction, 2);


            
            // Wait, the calculation usually works like:
            // Transaction Amount
            // - Platform Commission
            // - Marketplace Commission
            // = Sub-merchant Payout
            
            // So logic:
            if (rule.ReceiverRole.Equals("Platform", StringComparison.OrdinalIgnoreCase))
            {
                 platformTotal += deduction;
            }
            else
            {
                 // Assume other rules define Marketplace Commission
                 subMerchantTotal += deduction; 
            }
            
            currentAmount -= deduction;
        }

        return new SplitResult(platformTotal, subMerchantTotal, currentAmount);
    }

    public SplitResult CalculateRefund(decimal refundAmount, decimal originalTransactionAmount, SplitResult originalSplit)
    {
        if (originalTransactionAmount == 0) return new SplitResult(0, 0, 0);

        decimal ratio = refundAmount / originalTransactionAmount;

        decimal platformRefund = Math.Round(originalSplit.PlatformAmount * ratio, 2);
        decimal subMerchantRefund = Math.Round(originalSplit.SubMerchantAmount * ratio, 2);
        
        // Calculate remaining based on the total refund to ensure sum equals refundAmount
        decimal allocatedSoFar = platformRefund + subMerchantRefund;
        decimal remainingRefund = refundAmount - allocatedSoFar;

        return new SplitResult(platformRefund, subMerchantRefund, remainingRefund);
    }
}
