using Payment.Domain.Common;
using Payment.Domain.Enums;

namespace Payment.Domain.Entities;

/// <summary>
/// Pricing - what we charge to merchants.
/// </summary>
public class MerchantCommissionRate : BaseEntity
{
    public Guid MerchantId { get; private set; }
    public CardBrand CardBrand { get; private set; }
    public CardType? CardType { get; private set; }
    public short InstallmentCount { get; private set; } = 1;
    
    public decimal CommissionRate { get; private set; }  // Percentage (e.g., 2.5000)
    public decimal? FixedFee { get; private set; }       // Per-transaction flat fee
    
    public DateTime? ValidFrom { get; private set; }
    public DateTime? ValidTo { get; private set; }
    
    // Navigation
    public Merchant Merchant { get; private set; } = null!;
    
    private MerchantCommissionRate() { } // For EF Core
    
    public MerchantCommissionRate(
        Guid merchantId,
        CardBrand cardBrand,
        decimal commissionRate,
        CardType? cardType = null,
        short installmentCount = 1,
        decimal? fixedFee = null,
        DateTime? validFrom = null,
        DateTime? validTo = null)
    {
        MerchantId = merchantId;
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
