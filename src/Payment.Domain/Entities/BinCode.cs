using Payment.Domain.Common;
using Payment.Domain.Enums;

namespace Payment.Domain.Entities;

/// <summary>
/// BIN ranges for card identification.
/// Uses INT for efficient range queries: WHERE bin BETWEEN bin_min AND bin_max
/// </summary>
public class BinCode : BaseEntity
{
    public int BinMin { get; private set; }  // Start of BIN range (e.g., 45678901)
    public int BinMax { get; private set; }  // End of BIN range (e.g., 45678999)
    
    public string? BankCode { get; private set; }
    public string? BankName { get; private set; }
    public CardType? CardType { get; private set; }
    public CardAssociation? CardAssociation { get; private set; }
    public CardBrand? CardBrand { get; private set; }
    public bool IsCommercial { get; private set; }

    private BinCode() { } // For EF Core

    public BinCode(
        int binMin, 
        int binMax, 
        string? bankCode = null,
        string? bankName = null,
        CardType? cardType = null, 
        CardAssociation? cardAssociation = null,
        CardBrand? cardBrand = null,
        bool isCommercial = false)
    {
        ValidateBinRange(binMin, binMax);
        
        BinMin = binMin;
        BinMax = binMax;
        BankCode = bankCode;
        BankName = bankName;
        CardType = cardType;
        CardAssociation = cardAssociation;
        CardBrand = cardBrand;
        IsCommercial = isCommercial;
    }

    public void Update(
        int binMin, 
        int binMax, 
        string? bankCode,
        string? bankName,
        CardType? cardType, 
        CardAssociation? cardAssociation,
        CardBrand? cardBrand,
        bool isCommercial)
    {
        ValidateBinRange(binMin, binMax);
        
        BinMin = binMin;
        BinMax = binMax;
        BankCode = bankCode;
        BankName = bankName;
        CardType = cardType;
        CardAssociation = cardAssociation;
        CardBrand = cardBrand;
        IsCommercial = isCommercial;
        UpdatedAt = DateTime.UtcNow;
    }

    private static void ValidateBinRange(int binMin, int binMax)
    {
        if (binMin > binMax)
            throw new ArgumentException($"BinMin ({binMin}) cannot be greater than BinMax ({binMax}).");
    }
}
