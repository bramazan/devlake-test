using Payment.Domain.Common;
using Payment.Domain.Enums;

namespace Payment.Domain.Entities;

/// <summary>
/// Tokenized/saved cards for returning customers.
/// Belongs to buyer, not merchant (PF model).
/// </summary>
public class Card : BaseEntity, IAggregateRoot
{
    public Guid? BuyerId { get; private set; }
    
    public string CardToken { get; private set; } = string.Empty;
    public string Last4 { get; private set; } = string.Empty;
    public int BinNumber { get; private set; }
    
    public CardAssociation? CardAssociation { get; private set; }
    public CardBrand? CardBrand { get; private set; }
    public CardType? CardType { get; private set; }
    
    // Expiry info - needed for: display to user, expire detection, 3DS flows
    public short? ExpiryMonth { get; private set; }  // 1-12
    public short? ExpiryYear { get; private set; }   // 2025, 2026, etc.
    public string? HolderName { get; private set; }
    
    public bool IsDefault { get; private set; }
    public bool IsActive { get; private set; } = true;
    
    // Navigation
    public Buyer? Buyer { get; private set; }
    
    private Card() { } // For EF Core
    
    public Card(
        string cardToken,
        string last4,
        int binNumber,
        Guid? buyerId = null,
        CardAssociation? cardAssociation = null,
        CardBrand? cardBrand = null,
        CardType? cardType = null,
        short? expiryMonth = null,
        short? expiryYear = null,
        string? holderName = null,
        bool isDefault = false)
    {
        CardToken = cardToken;
        Last4 = last4;
        BinNumber = binNumber;
        BuyerId = buyerId;
        CardAssociation = cardAssociation;
        CardBrand = cardBrand;
        CardType = cardType;
        ExpiryMonth = expiryMonth;
        ExpiryYear = expiryYear;
        HolderName = holderName;
        IsDefault = isDefault;
        IsActive = true;
    }
    
    public void SetBuyer(Guid buyerId)
    {
        BuyerId = buyerId;
    }
    
    public void SetAsDefault()
    {
        IsDefault = true;
        UpdatedAt = DateTime.UtcNow;
    }
    
    public void RemoveDefault()
    {
        IsDefault = false;
        UpdatedAt = DateTime.UtcNow;
    }
    
    public void Deactivate()
    {
        IsActive = false;
        UpdatedAt = DateTime.UtcNow;
    }
    
    public void Activate()
    {
        IsActive = true;
        UpdatedAt = DateTime.UtcNow;
    }
}
