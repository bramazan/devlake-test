using Payment.Domain.Common;

namespace Payment.Domain.Entities;

public class Bin : BaseEntity, IAggregateRoot
{
    public long BinRangeMin { get; private set; }
    public long BinRangeMax { get; private set; }
    public string BankCode { get; private set; }
    public string CardBrand { get; private set; } // Visa, Master, Troy
    public string CardType { get; private set; } // Credit, Debit, Prepaid
    public bool IsCommercial { get; private set; }
    public bool IsTurkish { get; private set; }

    // Required for EF Core
    private Bin() { }

    public Bin(long binRangeMin, long binRangeMax, string bankCode, string cardBrand, string cardType, bool isCommercial, bool isTurkish)
    {
        ValidateBinRange(binRangeMin, binRangeMax);
        
        if (string.IsNullOrWhiteSpace(bankCode))
            throw new ArgumentException("Bank code is required.", nameof(bankCode));

        BinRangeMin = binRangeMin;
        BinRangeMax = binRangeMax;
        BankCode = bankCode;
        CardBrand = cardBrand;
        CardType = cardType;
        IsCommercial = isCommercial;
        IsTurkish = isTurkish;
    }

    public void Update(long binRangeMin, long binRangeMax, string bankCode, string cardBrand, string cardType, bool isCommercial, bool isTurkish)
    {
        ValidateBinRange(binRangeMin, binRangeMax);
        
        if (string.IsNullOrWhiteSpace(bankCode))
            throw new ArgumentException("Bank code is required.", nameof(bankCode));

        BinRangeMin = binRangeMin;
        BinRangeMax = binRangeMax;
        BankCode = bankCode;
        CardBrand = cardBrand;
        CardType = cardType;
        IsCommercial = isCommercial;
        IsTurkish = isTurkish;
    }

    private static void ValidateBinRange(long binRangeMin, long binRangeMax)
    {
        // Validate that both are 6 or 8 digits FIRST
        if (!IsValidBinLength(binRangeMin))
            throw new ArgumentException($"BinRangeMin must be 6 or 8 digits. Got: {binRangeMin}", nameof(binRangeMin));
        
        if (!IsValidBinLength(binRangeMax))
            throw new ArgumentException($"BinRangeMax must be 6 or 8 digits. Got: {binRangeMax}", nameof(binRangeMax));
        
        // Both should be the same length (6 or 8 digits)
        int minLength = binRangeMin.ToString().Length;
        int maxLength = binRangeMax.ToString().Length;
        
        if (minLength != maxLength)
            throw new ArgumentException($"BinRangeMin and BinRangeMax must have the same length. Min: {minLength} digits, Max: {maxLength} digits.");
        
        // Finally check that Min <= Max
        if (binRangeMin > binRangeMax)
            throw new ArgumentException($"BinRangeMin ({binRangeMin}) cannot be greater than BinRangeMax ({binRangeMax}).");
    }

    private static bool IsValidBinLength(long binValue)
    {
        int length = binValue.ToString().Length;
        return length == 6 || length == 8;
    }
}
