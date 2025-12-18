using Payment.Domain.Common;
using Payment.Domain.Enums;

namespace Payment.Domain.ValueObjects;

public class SplitRule : IEquatable<SplitRule>
{
    public SplitRuleType Type { get; private set; }
    public decimal FixedAmount { get; private set; }
    public decimal Percentage { get; private set; } // 0-100
    public string ReceiverRole { get; private set; } // e.g., "Platform", "MarketplaceOwner"

    public SplitRule(SplitRuleType type, decimal fixedAmount, decimal percentage, string receiverRole)
    {
        if (percentage < 0 || percentage > 100)
            throw new ArgumentException("Percentage must be between 0 and 100.", nameof(percentage));
        
        if (fixedAmount < 0)
             throw new ArgumentException("Fixed amount cannot be negative.", nameof(fixedAmount));

        if (string.IsNullOrWhiteSpace(receiverRole))
            throw new ArgumentException("Receiver role is required.", nameof(receiverRole));

        Type = type;
        FixedAmount = fixedAmount;
        Percentage = percentage;
        ReceiverRole = receiverRole;
    }

    public bool Equals(SplitRule? other)
    {
        if (ReferenceEquals(null, other)) return false;
        if (ReferenceEquals(this, other)) return true;
        return Type == other.Type && FixedAmount == other.FixedAmount && Percentage == other.Percentage && ReceiverRole == other.ReceiverRole;
    }

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(null, obj)) return false;
        if (ReferenceEquals(this, obj)) return true;
        if (obj.GetType() != this.GetType()) return false;
        return Equals((SplitRule)obj);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine((int)Type, FixedAmount, Percentage, ReceiverRole);
    }
}
