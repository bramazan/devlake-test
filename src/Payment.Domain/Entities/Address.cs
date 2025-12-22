using Payment.Domain.Common;
using Payment.Domain.Enums;

namespace Payment.Domain.Entities;

/// <summary>
/// Unified address entity for merchants and buyers.
/// Uses flat structure instead of embedded AddressInfo.
/// </summary>
public class Address : BaseEntity
{
    public AddressType AddressType { get; private set; }
    
    public string? ContactName { get; private set; }
    
    // City FK (references City.Code)
    public string CityCode { get; private set; } = string.Empty;
    public City? City { get; private set; }
    
    // Flat address fields (replaces AddressInfo VO)
    public string Country { get; private set; } = "TUR";
    public string AddressLine { get; private set; } = string.Empty;
    public string? PostalCode { get; private set; }
    
    public bool IsActive { get; private set; } = true;
    
    private Address() { } // EF Core için
    
    public Address(
        AddressType addressType,
        string cityCode,
        string addressLine,
        string? contactName = null,
        string? postalCode = null,
        string country = "TUR")
    {
        AddressType = addressType;
        CityCode = cityCode;
        AddressLine = addressLine;
        ContactName = contactName;
        PostalCode = postalCode;
        Country = country;
        IsActive = true;
    }
    
    public void Update(
        string cityCode,
        string addressLine,
        string? contactName = null,
        string? postalCode = null,
        string country = "TUR")
    {
        CityCode = cityCode;
        AddressLine = addressLine;
        ContactName = contactName;
        PostalCode = postalCode;
        Country = country;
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
