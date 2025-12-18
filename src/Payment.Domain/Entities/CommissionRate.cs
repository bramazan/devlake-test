using Payment.Domain.Common;

namespace Payment.Domain.Entities;

/// <summary>
/// Commission rate configuration for bank transactions.
/// Can be global (no MerchantId) or merchant-specific.
/// </summary>
public class CommissionRate : BaseEntity
{
    /// <summary>Bank code (e.g., "GARANTI", "ISBANK")</summary>
    public string BankCode { get; set; } = string.Empty;
    
    /// <summary>Card association (Visa, Mastercard, Troy) - null for all</summary>
    public string? CardAssociation { get; set; }
    
    /// <summary>Card type (Credit, Debit, Prepaid) - null for all</summary>
    public string? CardType { get; set; }
    
    /// <summary>Installment count (1 = single payment)</summary>
    public int Installment { get; set; } = 1;
    
    /// <summary>Commission rate as percentage (e.g., 2.5 for 2.5%)</summary>
    public decimal Rate { get; set; }
    
    /// <summary>Fixed fee per transaction</summary>
    public decimal FixedFee { get; set; }
    
    /// <summary>Merchant ID for merchant-specific rates - null for global rates</summary>
    public Guid? MerchantId { get; set; }
    
    /// <summary>Whether this rate is currently active</summary>
    public bool IsActive { get; set; } = true;
    
    /// <summary>Currency for the commission rate (e.g., "TRY", "USD")</summary>
    public string Currency { get; set; } = "TRY";
    
    // Navigation
    public Merchant? Merchant { get; set; }
}
