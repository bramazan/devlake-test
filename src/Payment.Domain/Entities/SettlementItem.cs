using Payment.Domain.Common;
using Payment.Domain.Enums;

namespace Payment.Domain.Entities;

/// <summary>
/// Represents a single transaction item within a settlement.
/// Each item corresponds to either a sale or refund transaction.
/// </summary>
public class SettlementItem : BaseEntity
{
    /// <summary>Settlement this item belongs to</summary>
    public Guid SettlementId { get; private set; }
    
    /// <summary>Original transaction ID</summary>
    public Guid TransactionId { get; private set; }
    
    /// <summary>Date of the original transaction</summary>
    public DateOnly TransactionDate { get; private set; }
    
    /// <summary>Type of item (Sale or Refund)</summary>
    public SettlementItemType ItemType { get; private set; }
    
    /// <summary>Gross amount of the transaction (DECIMAL 19,4)</summary>
    public decimal GrossAmount { get; private set; }
    
    /// <summary>Commission rate applied (DECIMAL 8,4 - percentage)</summary>
    public decimal CommissionRate { get; private set; }
    
    /// <summary>Commission amount calculated (DECIMAL 19,4)</summary>
    public decimal CommissionAmount { get; private set; }
    
    /// <summary>Fixed fee applied (DECIMAL 19,4)</summary>
    public decimal FixedFee { get; private set; }
    
    /// <summary>Net amount after deductions (DECIMAL 19,4)</summary>
    public decimal NetAmount { get; private set; }
    
    // Navigation Properties
    public Settlement Settlement { get; private set; } = null!;
    public Transaction Transaction { get; private set; } = null!;
    
    private SettlementItem() { } // EF Core

    /// <summary>
    /// Creates a new settlement item for a sale transaction.
    /// </summary>
    public static SettlementItem CreateSale(
        Guid settlementId,
        Guid transactionId,
        DateOnly transactionDate,
        decimal grossAmount,
        decimal commissionRate,
        decimal fixedFee = 0)
    {
        var commissionAmount = grossAmount * (commissionRate / 100m);
        var netAmount = grossAmount - commissionAmount - fixedFee;
        
        return new SettlementItem
        {
            SettlementId = settlementId,
            TransactionId = transactionId,
            TransactionDate = transactionDate,
            ItemType = SettlementItemType.Sale,
            GrossAmount = grossAmount,
            CommissionRate = commissionRate,
            CommissionAmount = Math.Round(commissionAmount, 4),
            FixedFee = fixedFee,
            NetAmount = Math.Round(netAmount, 4)
        };
    }

    /// <summary>
    /// Creates a new settlement item for a refund transaction.
    /// Note: For refunds, commission may be partially or fully returned.
    /// </summary>
    public static SettlementItem CreateRefund(
        Guid settlementId,
        Guid transactionId,
        DateOnly transactionDate,
        decimal refundAmount,
        decimal commissionRate,
        bool returnCommission = true)
    {
        // For refunds, commission is typically returned to merchant
        var commissionAmount = returnCommission 
            ? refundAmount * (commissionRate / 100m) 
            : 0;
        var netAmount = refundAmount - commissionAmount;
        
        return new SettlementItem
        {
            SettlementId = settlementId,
            TransactionId = transactionId,
            TransactionDate = transactionDate,
            ItemType = SettlementItemType.Refund,
            GrossAmount = refundAmount,
            CommissionRate = commissionRate,
            CommissionAmount = Math.Round(commissionAmount, 4),
            FixedFee = 0, // Fixed fees not typically charged on refunds
            NetAmount = Math.Round(netAmount, 4)
        };
    }
}
