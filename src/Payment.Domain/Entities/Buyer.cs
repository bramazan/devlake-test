using Payment.Domain.Common;

namespace Payment.Domain.Entities;

/// <summary>
/// Buyer information. Optional - some transactions may not have buyer details.
/// </summary>
public class Buyer : BaseEntity
{
    public Guid? TransactionId { get; private set; }
    public Transaction? Transaction { get; private set; }
    
    // Address FKs (as per DB design v2)
    public Guid? BillingAddressId { get; private set; }
    public Address? BillingAddress { get; private set; }
    
    public Guid? ShippingAddressId { get; private set; }
    public Address? ShippingAddress { get; private set; }
    
    // Contact info
    public string? Email { get; private set; }
    public string? Phone { get; private set; }
    
    // IP Address (PostgreSQL inet type - stored as string)
    public string? IpAddress { get; private set; }
    
    private Buyer() { } // EF Core için
    
    public Buyer(
        string? email = null,
        string? phone = null,
        string? ipAddress = null,
        Guid? transactionId = null)
    {
        Email = email;
        Phone = phone;
        IpAddress = ipAddress;
        TransactionId = transactionId;
    }
    
    public void SetTransaction(Guid transactionId)
    {
        TransactionId = transactionId;
    }
    
    public void SetBillingAddress(Address address)
    {
        BillingAddress = address;
        BillingAddressId = address.Id;
    }
    
    public void SetShippingAddress(Address address)
    {
        ShippingAddress = address;
        ShippingAddressId = address.Id;
    }
    
    public void SetIpAddress(string ipAddress)
    {
        IpAddress = ipAddress;
    }
    
    public void UpdateContact(string? email, string? phone)
    {
        Email = email;
        Phone = phone;
        UpdatedAt = DateTime.UtcNow;
    }
}
