using Payment.Domain.Common;
using Payment.Domain.Enums;
using Payment.Domain.ValueObjects;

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

    public AddressInfo Info { get; private set; }
    
    // Audit fields
    public Guid? CreatedBy { get; private set; }
    public Guid? UpdatedBy { get; private set; }
    
    // Soft delete
    public bool IsActive { get; private set; } = true;
    
#pragma warning disable CS8618
    private Address() { } // EF Core için
#pragma warning restore CS8618

    public Address(
        AddressType addressType,
        string contactName,
        AddressInfo info,
        Guid? createdBy = null)
    {
        AddressType = addressType;
        ContactName = contactName;
        Info = info;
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
