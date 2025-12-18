namespace Payment.Domain.ValueObjects;

/// <summary>
/// Represents a Dynamic Currency Conversion (DCC) offer presented to a cardholder.
/// Contains all necessary information for the cardholder to make an informed decision
/// about which currency to pay in.
/// </summary>
public class DccOffer
{
    /// <summary>
    /// Original transaction amount in merchant's currency
    /// </summary>
    public decimal MerchantAmount { get; init; }
    
    /// <summary>
    /// Merchant's currency code (ISO 4217)
    /// </summary>
    public string MerchantCurrency { get; init; } = string.Empty;
    
    /// <summary>
    /// Converted amount in cardholder's currency
    /// </summary>
    public decimal CardholderAmount { get; init; }
    
    /// <summary>
    /// Cardholder's card currency code (ISO 4217)
    /// </summary>
    public string CardholderCurrency { get; init; } = string.Empty;
    
    /// <summary>
    /// Base exchange rate (from merchant currency to cardholder currency)
    /// </summary>
    public decimal ExchangeRate { get; init; }
    
    /// <summary>
    /// Merchant's markup/spread rate (e.g., 0.035 for 3.5%)
    /// </summary>
    public decimal SpreadRate { get; init; }
    
    /// <summary>
    /// Total markup amount charged to cardholder
    /// </summary>
    public decimal MarkupAmount { get; init; }
    
    /// <summary>
    /// Total effective rate including spread (ExchangeRate * (1 + SpreadRate))
    /// </summary>
    public decimal TotalRate { get; init; }
    
    /// <summary>
    /// Timestamp until which this offer is valid (typically 5 minutes)
    /// </summary>
    public DateTime ValidUntil { get; init; }

    public DccOffer(
        decimal merchantAmount,
        string merchantCurrency,
        decimal cardholderAmount,
        string cardholderCurrency,
        decimal exchangeRate,
        decimal spreadRate,
        decimal markupAmount,
        decimal totalRate,
        DateTime validUntil)
    {
        if (merchantAmount <= 0)
            throw new ArgumentException("Merchant amount must be positive", nameof(merchantAmount));
        
        if (cardholderAmount <= 0)
            throw new ArgumentException("Cardholder amount must be positive", nameof(cardholderAmount));
        
        if (exchangeRate <= 0)
            throw new ArgumentException("Exchange rate must be positive", nameof(exchangeRate));
        
        if (spreadRate < 0 || spreadRate > 0.06m)
            throw new ArgumentException("Spread rate must be between 0% and 6%", nameof(spreadRate));
        
        if (string.IsNullOrWhiteSpace(merchantCurrency))
            throw new ArgumentException("Merchant currency is required", nameof(merchantCurrency));
        
        if (string.IsNullOrWhiteSpace(cardholderCurrency))
            throw new ArgumentException("Cardholder currency is required", nameof(cardholderCurrency));
        
        if (merchantCurrency == cardholderCurrency)
            throw new ArgumentException("Merchant and cardholder currencies must be different for DCC");

        MerchantAmount = merchantAmount;
        MerchantCurrency = merchantCurrency;
        CardholderAmount = cardholderAmount;
        CardholderCurrency = cardholderCurrency;
        ExchangeRate = exchangeRate;
        SpreadRate = spreadRate;
        MarkupAmount = markupAmount;
        TotalRate = totalRate;
        ValidUntil = validUntil;
    }
}
