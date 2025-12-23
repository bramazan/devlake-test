using Payment.Domain.Common;
using Payment.Domain.Enums;

namespace Payment.Domain.Entities;

/// <summary>
/// Payment gateway connectors/adapters.
/// </summary>
public class Connector : BaseEntity, IAggregateRoot
{
    public Guid BankId { get; private set; }
    
    public string Name { get; private set; } = string.Empty;  // e.g., "Nestpay", "Garanti VPOS"
    public ConnectorType Type { get; private set; }           // bank_integration, payment_facilitator
    public bool IsActive { get; private set; } = true;
    
    // Navigation
    public Bank Bank { get; private set; } = null!;
    public ICollection<ConnectorConfiguration> Configurations { get; private set; } = new List<ConnectorConfiguration>();
    public ICollection<InstallmentInfo> InstallmentInfos { get; private set; } = new List<InstallmentInfo>();

    protected Connector() { } // For EF Core

    public Connector(Guid bankId, string name, ConnectorType type, bool isActive = true)
    {
        BankId = bankId;
        Name = name;
        Type = type;
        IsActive = isActive;
    }

    public void Update(string name, ConnectorType type, bool isActive)
    {
        Name = name;
        Type = type;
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