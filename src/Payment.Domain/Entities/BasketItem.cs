using Payment.Domain.Common;

namespace Payment.Domain.Entities;

/// <summary>
/// Opsiyonel sepet kalemi. Bankalar tarafından zorunlu tutulmaz.
/// Merchant analitikleri, fraud tespiti ve ihtilaf çözümü için kullanılabilir.
/// </summary>
public class BasketItem : BaseEntity
{
    public Guid TransactionId { get; private set; }
    public Transaction Transaction { get; private set; } = null!;
    
    public string? ExternalId { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public decimal Price { get; private set; }  // DECIMAL(19,4) in DB
    public int Quantity { get; private set; } = 1;
    
    private BasketItem() { } // EF Core için
    
    public BasketItem(
        Guid transactionId,
        string name,
        decimal price,
        int quantity = 1,
        string? externalId = null)
    {
        TransactionId = transactionId;
        Name = name;
        Price = price;
        Quantity = quantity;
        ExternalId = externalId;
    }
}
