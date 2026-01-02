using Payment.Domain.Common;

namespace Payment.Domain.Entities;

/// <summary>
/// Currency reference data for supported payment currencies.
/// Primary key is the ISO 4217 currency code (e.g., "TRY", "USD", "EUR").
/// </summary>
public class Currency
{
    /// <summary>ISO 4217 currency code (e.g., "TRY", "USD", "EUR")</summary>
    public string Code { get; private set; } = null!;

    /// <summary>Currency name (e.g., "Turkish Lira", "US Dollar", "Euro")</summary>
    public string Name { get; private set; } = null!;

    /// <summary>Currency symbol (e.g., "₺", "$", "€")</summary>
    public string Symbol { get; private set; } = null!;

    /// <summary>ISO 4217 numeric code (e.g., "949" for TRY, "840" for USD, "978" for EUR)</summary>
    public string NumericCode { get; private set; } = null!;

    /// <summary>Number of decimal places (e.g., 2 for most currencies)</summary>
    public int DecimalPlaces { get; private set; } = 2;

    /// <summary>Whether this currency is active for use</summary>
    public bool IsActive { get; private set; } = true;

    private Currency() { } // For EF Core

    public static Currency Create(string code, string name, string symbol, string numericCode, int decimalPlaces = 2)
    {
        if (string.IsNullOrWhiteSpace(code))
            throw new ArgumentException("Currency code is required", nameof(code));
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Currency name is required", nameof(name));
        if (string.IsNullOrWhiteSpace(symbol))
            throw new ArgumentException("Currency symbol is required", nameof(symbol));
        if (string.IsNullOrWhiteSpace(numericCode))
            throw new ArgumentException("Currency numeric code is required", nameof(numericCode));

        return new Currency
        {
            Code = code.Trim().ToUpperInvariant(),
            Name = name.Trim(),
            Symbol = symbol.Trim(),
            NumericCode = numericCode.Trim(),
            DecimalPlaces = decimalPlaces
        };
    }

    public void Deactivate() => IsActive = false;
    public void Activate() => IsActive = true;
}
