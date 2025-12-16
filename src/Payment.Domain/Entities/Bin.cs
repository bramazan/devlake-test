using Payment.Domain.Common;

namespace Payment.Domain.Entities;

public class Bin : BaseEntity, IAggregateRoot
{
    public string BinCode { get; private set; }
    public string BankCode { get; private set; }
    public string CardBrand { get; private set; } // Visa, Master, Troy
    public string CardType { get; private set; } // Credit, Debit, Prepaid
    public bool IsCommercial { get; private set; }
    public bool IsTurkish { get; private set; }

    // Required for EF Core
    private Bin() { }

    public Bin(string binCode, string bankCode, string cardBrand, string cardType, bool isCommercial, bool isTurkish)
    {
        if (string.IsNullOrWhiteSpace(binCode) || (binCode.Length != 6 && binCode.Length != 8))
            throw new ArgumentException("Bin code must be 6 or 8 digits.", nameof(binCode));
        
        if (string.IsNullOrWhiteSpace(bankCode))
            throw new ArgumentException("Bank code is required.", nameof(bankCode));

        BinCode = binCode;
        BankCode = bankCode;
        CardBrand = cardBrand;
        CardType = cardType;
        IsCommercial = isCommercial;
        IsTurkish = isTurkish;
    }

    public void Update(string bankCode, string cardBrand, string cardType, bool isCommercial, bool isTurkish)
    {
        if (string.IsNullOrWhiteSpace(bankCode))
            throw new ArgumentException("Bank code is required.", nameof(bankCode));

        BankCode = bankCode;
        CardBrand = cardBrand;
        CardType = cardType;
        IsCommercial = isCommercial;
        IsTurkish = isTurkish;
    }
}
