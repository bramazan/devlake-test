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
    
    // Recursive Hierarchy
    public Guid? ParentId { get; private set; }
    public virtual Merchant? Parent { get; private set; }
    public virtual ICollection<Merchant> SubMerchants { get; private set; } = new List<Merchant>();
    public virtual ICollection<SplitRule> SplitRules { get; private set; } = new List<SplitRule>();

#pragma warning disable CS8618
    private Merchant() { } // For EF Core
#pragma warning restore CS8618

    public Merchant(string name, string taxId, string mcc, string email, string contactPhone, AddressInfo address, bool isMarketplace, string? url = null, string? settings = null, Guid? parentId = null)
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
        ParentId = parentId;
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

    public void SetParent(Guid? parentId)
    {
        ParentId = parentId;
        UpdatedAt = DateTime.UtcNow;
    }

    public void AddSplitRule(SplitRule rule)
    {
        SplitRules.Add(rule);
        UpdatedAt = DateTime.UtcNow;
    }
    
    public void ClearSplitRules()
    {
        SplitRules.Clear();
        UpdatedAt = DateTime.UtcNow;
    }

    public void Anonymize()
    {
        var suffix = Guid.NewGuid().ToString()[..8];
        Name = "Deleted Merchant";
        TaxId = "0000000000";
        Email = $"deleted_{suffix}@privacy.com";
        ContactPhone = "0000000000";
        Address = new AddressInfo("Deleted", "Deleted", "Deleted", "Deleted", "Deleted");
        Url = null;
        Settings = null;
        IsActive = false;
        Status = MerchantStatus.Passive; // Assuming Passive or Terminated
        UpdatedAt = DateTime.UtcNow;
    }
}