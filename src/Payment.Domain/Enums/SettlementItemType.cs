namespace Payment.Domain.Enums;

/// <summary>
/// Type of item in a settlement.
/// </summary>
public enum SettlementItemType
{
    /// <summary>A sale transaction</summary>
    Sale,
    
    /// <summary>A refund transaction</summary>
    Refund
}
