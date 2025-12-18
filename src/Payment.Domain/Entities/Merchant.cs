using Payment.Domain.Common;
using Payment.Domain.Enums;
using Payment.Domain.ValueObjects;

namespace Payment.Domain.Entities;

public class Merchant : BaseEntity, IAggregateRoot
{
    public string Name { get; internal set; } = string.Empty;
    public string TaxId { get; internal set; } = string.Empty;
    public string Mcc { get; internal set; } = string.Empty;
    public string Email { get; internal set; } = string.Empty;
    public string ContactPhone { get; internal set; } = string.Empty;
    public MerchantStatus Status { get; internal set; }
    public bool IsMarketplace { get; internal set; }
    public AddressInfo Address { get; internal set; } = new AddressInfo("", null, "TUR", null, "");
    public string? Url { get; internal set; }
    public string? PreferredBankCode { get; internal set; }
    public string? Settings { get; internal set; }
    public bool IsActive { get; internal set; }
    
    // DCC (Dynamic Currency Conversion) Configuration
    public bool DccEnabled { get; internal set; } = false;
    public decimal DccMarkupRate { get; internal set; } = 0.035m; // 3.5% default
    
    // Recursive Hierarchy
    public Guid? ParentId { get; private set; }
    public virtual Merchant? Parent { get; private set; }
    public virtual ICollection<Merchant> SubMerchants { get; private set; } = new List<Merchant>();
    public virtual ICollection<SplitRule> SplitRules { get; private set; } = new List<SplitRule>();

#pragma warning disable CS8618
    internal Merchant() 
    {
        Address = new AddressInfo("", null, "TUR", null, "");
    } // For EF Core and Testing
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