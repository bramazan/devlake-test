using Payment.Domain.Common;

namespace Payment.Domain.Entities;

/// <summary>
/// Smart routing rules for transaction routing.
/// </summary>
public class RoutingRule
{
    public int Id { get; private set; }  // serial PK
    
    public string Name { get; private set; } = string.Empty;
    public short Priority { get; private set; }  // Lower number = higher priority
    
    public Guid TargetConnectorConfigId { get; private set; }
    public Guid? FallbackConnectorConfigId { get; private set; }
    
    // Rule conditions (BIN, amount range, currency, etc.) as JSONB
    public string Conditions { get; private set; } = "{}";
    
    public bool IsActive { get; private set; } = true;
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }
    
    // Navigation
    public ConnectorConfiguration TargetConnectorConfig { get; private set; } = null!;
    public ConnectorConfiguration? FallbackConnectorConfig { get; private set; }

    protected RoutingRule() { } // For EF Core

    public static RoutingRule Create(
        string name, 
        short priority,
        Guid targetConnectorConfigId, 
        string conditions,
        Guid? fallbackConnectorConfigId = null)
    {
        if (string.IsNullOrWhiteSpace(name)) 
            throw new ArgumentException("Name cannot be empty");
        if (string.IsNullOrWhiteSpace(conditions)) 
            conditions = "{}";

        return new RoutingRule
        {
            Name = name,
            Priority = priority,
            TargetConnectorConfigId = targetConnectorConfigId,
            FallbackConnectorConfigId = fallbackConnectorConfigId,
            Conditions = conditions,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };
    }
    
    public void Update(
        string name,
        short priority,
        Guid targetConnectorConfigId,
        Guid? fallbackConnectorConfigId,
        string conditions,
        bool isActive)
    {
        Name = name;
        Priority = priority;
        TargetConnectorConfigId = targetConnectorConfigId;
        FallbackConnectorConfigId = fallbackConnectorConfigId;
        Conditions = conditions;
        IsActive = isActive;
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


