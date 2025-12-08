using Payment.Domain.Common;
using Payment.Domain.Enums;

namespace Payment.Domain.Entities;

public class Merchant : BaseEntity, IAggregateRoot
{
    public string Name { get; private set; }
    public string TaxId { get; private set; }
    public string Email { get; private set; }
    public string ContactPhone { get; private set; }
    public string Address { get; private set; }
    public MerchantStatus Status { get; private set; }
    public bool IsActive { get; private set; }
    public string? Settings { get; private set; }

    // Constructor for EF Core
    protected Merchant() { }

    public Merchant(string name, string taxId, string email, string contactPhone, string address, MerchantStatus status, bool isActive, string? settings)
    {
        Name = name;
        TaxId = taxId;
        Email = email;
        ContactPhone = contactPhone;
        Address = address;
        Status = status;
        IsActive = isActive;
        Settings = settings;
    }

    public void Update(string name, string taxId, string email, string contactPhone, string address, MerchantStatus status, bool isActive, string? settings)
    {
        Name = name;
        TaxId = taxId;
        Email = email;
        ContactPhone = contactPhone;
        Address = address;
        Status = status;
        IsActive = isActive;
        Settings = settings;
        UpdatedAt = DateTime.UtcNow;
    }
}