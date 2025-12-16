using Payment.Domain.Common;
using Payment.Domain.Enums;
using Payment.Domain.ValueObjects;

namespace Payment.Domain.Entities;

public class Merchant : BaseEntity, IAggregateRoot
{
    public string Name { get; private set; }
    public string TaxId { get; private set; }
    public string Mcc { get; private set; }
    public string Email { get; private set; }
    public string ContactPhone { get; private set; }
    public MerchantStatus Status { get; private set; }
    public bool IsMarketplace { get; private set; }
    public AddressInfo Address { get; private set; }
    public string? Url { get; private set; }
    public string? PreferredBankCode { get; private set; }
    public string? Settings { get; private set; }
    public bool IsActive { get; private set; }
    
#pragma warning disable CS8618
    private Merchant() { } // For EF Core
#pragma warning restore CS8618

    public Merchant(string name, string taxId, string mcc, string email, string contactPhone, AddressInfo address, bool isMarketplace, string? url = null, string? settings = null)
    {
        Name = name;
        TaxId = taxId;
        Mcc = mcc;
        Email = email;
        ContactPhone = contactPhone;
        Address = address;
        IsMarketplace = isMarketplace;
        Url = url;
        Settings = settings;
        Status = MerchantStatus.Active;
        IsActive = true;
        CreatedAt = DateTime.UtcNow;
    }

    public void Update(string name, string email, string contactPhone, AddressInfo address, string? url, string? settings, bool isActive, MerchantStatus status)
    {
        Name = name;
        Email = email;
        ContactPhone = contactPhone;
        Address = address;
        Url = url;
        Settings = settings;
        IsActive = isActive;
        Status = status;
        UpdatedAt = DateTime.UtcNow;
    }

    public void ChangeStatus(MerchantStatus status)
    {
        Status = status;
        UpdatedAt = DateTime.UtcNow;
    }
}