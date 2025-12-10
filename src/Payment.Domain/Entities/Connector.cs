using Payment.Domain.Common;
using Payment.Domain.Enums;

namespace Payment.Domain.Entities;

public class Connector : BaseEntity, IAggregateRoot
{
    public int ConnectorId { get; private set; }
    public string Name { get; private set; } // Nestpay, GarantiVPOS etc.
    public int? BankId { get; private set; } // Optional - bankaya özel ise
    public Bank? Bank { get; private set; }
    public ConnectorType Type { get; private set; } // bank_integration, payment_facilitator
    public bool IsActive { get; private set; }
    public string? SupportedFeatures { get; private set; } // JSONB

    // Constructor for EF Core
    protected Connector() { }

    public Connector(int connectorId, string name, int? bankId, ConnectorType type, bool isActive, string? supportedFeatures)
    {
        ConnectorId = connectorId;
        Name = name;
        BankId = bankId;
        Type = type;
        IsActive = isActive;
        SupportedFeatures = supportedFeatures;
    }

    public void Update(string name, int? bankId, ConnectorType type, bool isActive, string? supportedFeatures)
    {
        Name = name;
        BankId = bankId;
        Type = type;
        IsActive = isActive;
        SupportedFeatures = supportedFeatures;
        UpdatedAt = DateTime.UtcNow;
    }
}