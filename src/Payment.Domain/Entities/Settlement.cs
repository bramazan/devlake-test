using Payment.Domain.Common;
using Payment.Domain.Enums;

namespace Payment.Domain.Entities;

/// <summary>
/// Represents a settlement calculation for a merchant for a specific period.
/// A settlement aggregates all completed transactions and refunds to calculate
/// gross amount, commission, and net payout.
/// </summary>
public class Settlement : BaseEntity, IAggregateRoot
{
    /// <summary>Merchant ID this settlement belongs to</summary>
    public Guid MerchantId { get; private set; }
    
    /// <summary>Start date of the settlement period (inclusive)</summary>
    public DateOnly PeriodStart { get; private set; }
    
    /// <summary>End date of the settlement period (inclusive)</summary>
    public DateOnly PeriodEnd { get; private set; }
    
    /// <summary>Date when funds will be settled (after valour rules applied)</summary>
    public DateOnly SettlementDate { get; private set; }
    
    /// <summary>Total number of sale transactions in this settlement</summary>
    public int TotalTransactions { get; private set; }
    
    /// <summary>Total number of refund transactions in this settlement</summary>
    public int TotalRefunds { get; private set; }
    
    /// <summary>Gross amount before any deductions (DECIMAL 19,4)</summary>
    public decimal GrossAmount { get; private set; }
    
    /// <summary>Total commission deducted (DECIMAL 19,4)</summary>
    public decimal TotalCommission { get; private set; }
    
    /// <summary>Total fixed fees deducted (DECIMAL 19,4)</summary>
    public decimal TotalFixedFees { get; private set; }
    
    /// <summary>Net amount payable to merchant (DECIMAL 19,4)</summary>
    public decimal NetAmount { get; private set; }
    
    /// <summary>Currency code (ISO 4217)</summary>
    public string Currency { get; private set; } = "TRY";
    
    /// <summary>Current status of the settlement</summary>
    public SettlementStatus Status { get; private set; }
    
    /// <summary>Timestamp when settlement was calculated</summary>
    public DateTime CalculatedAt { get; private set; }
    
    // Navigation Properties
    public Merchant Merchant { get; private set; } = null!;
    public ICollection<SettlementItem> Items { get; private set; } = new List<SettlementItem>();
    
#pragma warning disable CS8618
    private Settlement() { } // EF Core
#pragma warning restore CS8618

    /// <summary>
    /// Creates a new settlement for a merchant and period.
    /// </summary>
    public Settlement(
        Guid merchantId,
        DateOnly periodStart,
        DateOnly periodEnd,
        DateOnly settlementDate,
        string currency = "TRY")
    {
        MerchantId = merchantId;
        PeriodStart = periodStart;
        PeriodEnd = periodEnd;
        SettlementDate = settlementDate;
        Currency = currency;
        Status = SettlementStatus.Pending;
        TotalTransactions = 0;
        TotalRefunds = 0;
        GrossAmount = 0;
        TotalCommission = 0;
        TotalFixedFees = 0;
        NetAmount = 0;
    }

    /// <summary>
    /// Adds a settlement item (transaction or refund) to this settlement.
    /// </summary>
    public void AddItem(SettlementItem item)
    {
        Items.Add(item);
        
        if (item.ItemType == SettlementItemType.Sale)
        {
            TotalTransactions++;
            GrossAmount += item.GrossAmount;
        }
        else
        {
            TotalRefunds++;
            GrossAmount -= item.GrossAmount; // Refunds reduce gross
        }
        
        TotalCommission += item.CommissionAmount;
        TotalFixedFees += item.FixedFee;
        
        RecalculateNet();
    }

    /// <summary>
    /// Marks the settlement as calculated.
    /// </summary>
    public void MarkAsCalculated()
    {
        Status = SettlementStatus.Calculated;
        CalculatedAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Marks the settlement as exported.
    /// </summary>
    public void MarkAsExported()
    {
        if (Status != SettlementStatus.Calculated)
            throw new InvalidOperationException($"Cannot export settlement in status {Status}");
            
        Status = SettlementStatus.Exported;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Marks the settlement as settled (funds transferred).
    /// </summary>
    public void MarkAsSettled()
    {
        if (Status != SettlementStatus.Exported && Status != SettlementStatus.Calculated)
            throw new InvalidOperationException($"Cannot settle in status {Status}");
            
        Status = SettlementStatus.Settled;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Recalculates the net amount based on gross and deductions.
    /// </summary>
    private void RecalculateNet()
    {
        NetAmount = GrossAmount - TotalCommission - TotalFixedFees;
    }

    /// <summary>
    /// Recalculate totals from items. Useful after loading from database.
    /// </summary>
    public void RecalculateTotals()
    {
        TotalTransactions = 0;
        TotalRefunds = 0;
        GrossAmount = 0;
        TotalCommission = 0;
        TotalFixedFees = 0;

        foreach (var item in Items)
        {
            if (item.ItemType == SettlementItemType.Sale)
            {
                TotalTransactions++;
                GrossAmount += item.GrossAmount;
            }
            else
            {
                TotalRefunds++;
                GrossAmount -= item.GrossAmount;
            }
            
            TotalCommission += item.CommissionAmount;
            TotalFixedFees += item.FixedFee;
        }

        RecalculateNet();
    }
}
