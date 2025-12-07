using Payment.Domain.Enums;

namespace Payment.Domain.Entities;

public class BinInfo
{
    public string BinNumber { get; set; } = string.Empty;
    public string BankName { get; set; } = string.Empty;
    public string BankCode { get; set; } = string.Empty;
    public CardType CardType { get; set; }
    public CardAssociation CardAssociation { get; set; }
    public CardBrand CardBrand { get; set; }
    public bool IsCommercial { get; set; }
}