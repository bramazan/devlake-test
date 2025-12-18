namespace Payment.Domain.Enums;

/// <summary>
/// Status of a settlement calculation.
/// </summary>
public enum SettlementStatus
{
    /// <summary>Settlement is pending calculation</summary>
    Pending,
    
    /// <summary>Settlement has been calculated</summary>
    Calculated,
    
    /// <summary>Settlement report has been exported</summary>
    Exported,
    
    /// <summary>Settlement has been completed (funds transferred)</summary>
    Settled
}
