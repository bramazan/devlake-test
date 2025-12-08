using Payment.Domain.Common;
using Payment.Domain.Enums;

namespace Payment.Domain.Entities;

public class BinInfo : BaseEntity
{
    public string BinNumber { get; private set; } = string.Empty;
    public string BankName { get; private set; } = string.Empty;
    public string BankCode { get; private set; } = string.Empty;
    public CardType CardType { get; private set; }
    public CardAssociation CardAssociation { get; private set; }
    public CardBrand CardBrand { get; private set; }
    public bool IsCommercial { get; private set; }

    private BinInfo() { } // For EF Core

    public BinInfo(string binNumber, string bankName, string bankCode,
        CardType cardType, CardAssociation cardAssociation, CardBrand cardBrand, bool isCommercial)
    {
        BinNumber = binNumber;
        BankName = bankName;
        BankCode = bankCode;
        CardType = cardType;
        CardAssociation = cardAssociation;
        CardBrand = cardBrand;
        IsCommercial = isCommercial;
    }

    public void Update(string bankName, string bankCode,
        CardType cardType, CardAssociation cardAssociation, CardBrand cardBrand, bool isCommercial)
    {
        BankName = bankName;
        BankCode = bankCode;
        CardType = cardType;
        CardAssociation = cardAssociation;
        CardBrand = cardBrand;
        IsCommercial = isCommercial;
        UpdatedAt = DateTime.UtcNow;
    }
}