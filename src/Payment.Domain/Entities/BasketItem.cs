using Payment.Domain.Common;

namespace Payment.Domain.Entities;

/// <summary>
/// Optional: Shopping cart items for analytics and fraud detection.
/// </summary>
public class BasketItem : BaseEntity
{
    public Guid TransactionId { get; private set; }
    
    public string Name { get; private set; } = string.Empty;
    public decimal Price { get; private set; }     // DECIMAL(19,4) in DB
    public short Quantity { get; private set; } = 1;
    public string? ExternalId { get; private set; }
    
    // Navigation
    public Transaction Transaction { get; private set; } = null!;
    
    private BasketItem() { } // EF Core
    
    public BasketItem(Guid transactionId, string name, decimal price, short quantity = 1, string? externalId = null)
    {
        TransactionId = transactionId;
        Name = name;
        Price = price;
        Quantity = quantity;
        ExternalId = externalId;
    }
}
