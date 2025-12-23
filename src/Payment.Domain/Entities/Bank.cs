using Payment.Domain.Common;

namespace Payment.Domain.Entities;

/// <summary>
/// Static list of banks.
/// </summary>
public class Bank : BaseEntity, IAggregateRoot
{
    /// <summary>TCMB bank code (unique identifier)</summary>
    public string Code { get; private set; } = string.Empty;
    
    public string Name { get; private set; } = string.Empty;
    public string? LogoUrl { get; private set; }
    public bool IsActive { get; private set; } = true;
    
    // Navigation
    public ICollection<Connector> Connectors { get; private set; } = new List<Connector>();
    public ICollection<BankCommissionRate> CommissionRates { get; private set; } = new List<BankCommissionRate>();

    protected Bank() { } // For EF Core

    public Bank(string code, string name, string? logoUrl = null, bool isActive = true)
    {
        Code = code;
        Name = name;
        LogoUrl = logoUrl;
        IsActive = isActive;
    }

    public void Update(string name, string? logoUrl, bool isActive)
    {
        Name = name;
        LogoUrl = logoUrl;
        IsActive = isActive;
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
}