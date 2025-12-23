using Payment.Domain.Common;
using Payment.Domain.Enums;

namespace Payment.Domain.Entities;

/// <summary>
/// Cost - what banks charge to us.
/// </summary>
public class BankCommissionRate : BaseEntity
{
    public Guid BankId { get; private set; }
    
    public CardBrand CardBrand { get; private set; }
    public CardType? CardType { get; private set; }
    public short InstallmentCount { get; private set; } = 1;
    
    public decimal CommissionRate { get; private set; }  // Percentage
    public decimal? FixedFee { get; private set; }       // Per-transaction flat fee
    
    public DateTime? ValidFrom { get; private set; }
    public DateTime? ValidTo { get; private set; }
    
    // Navigation
    public Bank Bank { get; private set; } = null!;
    
    private BankCommissionRate() { } // For EF Core
    
    public BankCommissionRate(
        Guid bankId,
        CardBrand cardBrand,
        decimal commissionRate,
        CardType? cardType = null,
        short installmentCount = 1,
        decimal? fixedFee = null,
        DateTime? validFrom = null,
        DateTime? validTo = null)
    {
        BankId = bankId;
        CardBrand = cardBrand;
        CommissionRate = commissionRate;
        CardType = cardType;
        InstallmentCount = installmentCount;
        FixedFee = fixedFee;
        ValidFrom = validFrom;
        ValidTo = validTo;
    }
    
    public void Update(
        decimal commissionRate,
        decimal? fixedFee,
        DateTime? validFrom,
        DateTime? validTo)
    {
        CommissionRate = commissionRate;
        FixedFee = fixedFee;
        ValidFrom = validFrom;
        ValidTo = validTo;
        UpdatedAt = DateTime.UtcNow;
    }
    
    public bool IsCurrentlyValid()
    {
        var now = DateTime.UtcNow;
        return (!ValidFrom.HasValue || ValidFrom.Value <= now) &&
               (!ValidTo.HasValue || ValidTo.Value >= now);
    }
}
