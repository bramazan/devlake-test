using Payment.Domain.ValueObjects;

namespace Payment.Contract.V1.Payments;

public class PaymentContractRequest
{
    public string MerchantId { get; set; } = string.Empty;
    
    /// <summary>
    /// Merchant's own reference ID for transaction tracking and querying.
    /// Equivalent to iyzico's conversationId or Moka's OtherTrxCode.
    /// </summary>
    public string? ExternalId { get; set; }
    
    /// <summary>
    /// Optional basket/cart identifier for grouping items.
    /// </summary>
    public string? BasketId { get; set; }
    
    public Money Amount { get; set; } = null!;
    public int Installment { get; set; } = 1;
    public CardInfo Card { get; set; } = null!;
    
    /// <summary>
    /// Transaction description shown on bank/card statement.
    /// </summary>
    public string? Description { get; set; }
    
    /// <summary>
    /// Optional buyer information for fraud detection and analytics.
    /// Recommended for production use.
    /// </summary>
    public BuyerDto? Buyer { get; set; }
    
    public AddressInfo? BillingAddress { get; set; }
    public AddressInfo? ShippingAddress { get; set; }
    
    /// <summary>
    /// Optional basket items for fraud detection and analytics.
    /// </summary>
    public List<BasketItemDto>? BasketItems { get; set; }
    
    public Dictionary<string, string> Metadata { get; set; } = new();
}

public class CardInfo
{
    public string HolderName { get; set; } = string.Empty;
    public string Number { get; set; } = string.Empty;
    public string ExpireMonth { get; set; } = string.Empty;
    public string ExpireYear { get; set; } = string.Empty;
    public string Cvv { get; set; } = string.Empty;
}

/// <summary>
/// Buyer information for enhanced fraud detection.
/// All fields are optional but recommended for production use.
/// </summary>
public class BuyerDto
{
    public string? Id { get; set; }
    public string? Name { get; set; }
    public string? Surname { get; set; }
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public string? IpAddress { get; set; }
    
    /// <summary>
    /// Turkish identity number (TC Kimlik) for fraud detection.
    /// </summary>
    public string? IdentityNumber { get; set; }
}

public class AddressInfo
{
    public string? ContactName { get; set; }
    public string? City { get; set; }
    public string? Country { get; set; }
    public string? Address { get; set; }
    public string? PostalCode { get; set; }
}

/// <summary>
/// Basket item for fraud detection and analytics.
/// </summary>
public class BasketItemDto
{
    public string? Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int Quantity { get; set; } = 1;
}
