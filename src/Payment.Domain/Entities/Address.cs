using Payment.Domain.Common;
using Payment.Domain.Enums;

namespace Payment.Domain.Entities;

/// <summary>
/// Birleştirilmiş adres varlığı. Hem fatura hem teslimat adresleri için kullanılır.
/// FK yönü: Transaction → Address (Address → Transaction DEĞİL)
/// Bu sayede adresler yeniden kullanılabilir.
/// </summary>
public class Address : BaseEntity
{
    public AddressType AddressType { get; private set; }
    
    public string ContactName { get; private set; } = string.Empty;
    public string City { get; private set; } = string.Empty;
    public string? District { get; private set; }
    public string Country { get; private set; } = "TUR";
    public string? PostalCode { get; private set; }
    public string AddressLine { get; private set; } = string.Empty;
    
    // Audit fields
    public Guid? CreatedBy { get; private set; }
    public Guid? UpdatedBy { get; private set; }
    
    // Soft delete
    public bool IsActive { get; private set; } = true;
    
    private Address() { } // EF Core için
    
    public Address(
        AddressType addressType,
        string contactName,
        string city,
        string addressLine,
        string? district = null,
        string country = "TUR",
        string? postalCode = null,
        Guid? createdBy = null)
    {
        AddressType = addressType;
        ContactName = contactName;
        City = city;
        AddressLine = addressLine;
        District = district;
        Country = country;
        PostalCode = postalCode;
        CreatedBy = createdBy;
        IsActive = true;
    }
    
    public void Deactivate()
    {
        IsActive = false;
    }
    
    public void Activate()
    {
        IsActive = true;
    }
}
