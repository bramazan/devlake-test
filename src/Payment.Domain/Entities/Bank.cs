using Payment.Domain.Common;

namespace Payment.Domain.Entities;

public class Bank : BaseEntity, IAggregateRoot
{
    public int BankId { get; private set; } // TCMB Bank Code
    public string Name { get; private set; }
    public string Code { get; private set; } // TCMB Bank Code
    public string? LogoUrl { get; private set; }
    public bool IsActive { get; private set; }

    // Constructor for EF Core
    protected Bank() { }

    public Bank(int bankId, string name, string code, string? logoUrl, bool isActive)
    {
        BankId = bankId;
        Name = name;
        Code = code;
        LogoUrl = logoUrl;
        IsActive = isActive;
    }

    public void Update(string name, string code, string? logoUrl, bool isActive)
    {
        Name = name;
        Code = code;
        LogoUrl = logoUrl;
        IsActive = isActive;
        UpdatedAt = DateTime.UtcNow;
    }
}