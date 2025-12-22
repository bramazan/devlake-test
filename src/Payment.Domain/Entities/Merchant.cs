using Payment.Domain.Common;
using Payment.Domain.ValueObjects;

namespace Payment.Domain.Entities;

/// <summary>
/// Main merchant entity. Supports marketplace hierarchy via ParentId.
/// Includes Turkey-specific fields (BKM, IBAN).
/// </summary>
public class Merchant : BaseEntity, IAggregateRoot
{
    // Basic Info
    public string Name { get; internal set; } = string.Empty;
    public string? LegalName { get; internal set; }  // Official name from tax certificate
    public string TaxId { get; internal set; } = string.Empty;
    public string? TaxOffice { get; internal set; }  // Vergi dairesi
    
    // Turkey-specific identifiers
    public string? BkmMemberId { get; internal set; }  // BKM üye numarası
    public string? Iban { get; internal set; }  // For settlement payments (max 34 chars)
    
    // Address FK (replaces embedded AddressInfo)
    public Guid? AddressId { get; internal set; }
    public Address? Address { get; internal set; }
    
    // Flags
    public bool IsMarketplace { get; internal set; }
    public bool IsActive { get; internal set; }
    
    // Recursive Hierarchy
    public Guid? ParentId { get; private set; }
    public virtual Merchant? Parent { get; private set; }
    public virtual ICollection<Merchant> SubMerchants { get; private set; } = new List<Merchant>();
    
    // Navigation (kept for business logic but will be removed in future phases)
    public virtual ICollection<SplitRule> SplitRules { get; private set; } = new List<SplitRule>();

#pragma warning disable CS8618
    internal Merchant() { } // For EF Core and Testing
#pragma warning restore CS8618

    public Merchant(
        string name, 
        string taxId, 
        bool isMarketplace, 
        string? legalName = null,
        string? taxOffice = null,
        string? bkmMemberId = null,
        string? iban = null,
        Guid? addressId = null,
        Guid? parentId = null)
    {
        Name = name;
        TaxId = taxId;
        IsMarketplace = isMarketplace;
        LegalName = legalName;
        TaxOffice = taxOffice;
        BkmMemberId = bkmMemberId;
        Iban = iban;
        AddressId = addressId;
        ParentId = parentId;
        IsActive = true;
        CreatedAt = DateTime.UtcNow;
    }

    public void Update(
        string name, 
        string? legalName,
        string? taxOffice,
        string? bkmMemberId,
        string? iban,
        Guid? addressId,
        bool isActive)
    {
        Name = name;
        LegalName = legalName;
        TaxOffice = taxOffice;
        BkmMemberId = bkmMemberId;
        Iban = iban;
        AddressId = addressId;
        IsActive = isActive;
        UpdatedAt = DateTime.UtcNow;
    }

    public void SetAddress(Address address)
    {
        Address = address;
        AddressId = address.Id;
        UpdatedAt = DateTime.UtcNow;
    }

    public void SetParent(Guid? parentId)
    {
        ParentId = parentId;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Activate()
    {
        IsActive = true;
        UpdatedAt = DateTime.UtcNow;
    }
    
    public void Deactivate()
    {
        IsActive = false;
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
        LegalName = null;
        TaxId = "0000000000";
        TaxOffice = null;
        BkmMemberId = null;
        Iban = null;
        AddressId = null;
        IsActive = false;
        UpdatedAt = DateTime.UtcNow;
    }
}