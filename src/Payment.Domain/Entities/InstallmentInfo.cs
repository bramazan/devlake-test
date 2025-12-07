using Payment.Domain.Enums;
using Payment.Domain.ValueObjects;

namespace Payment.Domain.Entities;

public class InstallmentInfo
{
    public string BinNumber { get; set; } = string.Empty;
    public Money Price { get; set; } = default!;
    public CardType CardType { get; set; }
    public CardAssociation CardAssociation { get; set; }
    public CardBrand CardBrand { get; set; }
    public string BankName { get; set; } = string.Empty;
    public string BankCode { get; set; } = string.Empty;
    public bool Force3ds { get; set; }
    public bool IsCommercial { get; set; }
    public List<InstallmentOption> InstallmentOptions { get; set; } = new();
}

public class InstallmentOption
{
    public int InstallmentNumber { get; set; }
    public Money InstallmentPrice { get; set; } = default!;
    public Money TotalPrice { get; set; } = default!;
}