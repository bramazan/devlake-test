using Payment.Domain.Common;
using Payment.Domain.ValueObjects;

namespace Payment.Domain.Entities;

public class ConnectorConfiguration : BaseEntity, IAggregateRoot
{
    public Guid ConfigurationId { get; private set; }
    public int ConnectorId { get; private set; }
    public Connector? Connector { get; private set; }
    public string Name { get; private set; } // Nestpay Production, Garanti Test etc.
    public string Mode { get; private set; } // test/production
    public string BaseUrl { get; private set; }

    // Encrypted credentials
    public SecretValue? ClientId { get; private set; }
    public SecretValue? ClientSecret { get; private set; }
    public SecretValue? ApiKey { get; private set; }
    public SecretValue? StoreKey { get; private set; }
    public string? ExtraCredentials { get; private set; } // JSONB - Encrypted

    public bool IsActive { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }

    // Constructor for EF Core
    protected ConnectorConfiguration() { }

    public ConnectorConfiguration(
        Guid configurationId,
        int connectorId,
        string name,
        string mode,
        string baseUrl,
        SecretValue? clientId,
        SecretValue? clientSecret,
        SecretValue? apiKey,
        SecretValue? storeKey,
        string? extraCredentials,
        bool isActive)
    {
        ConfigurationId = configurationId;
        ConnectorId = connectorId;
        Name = name;
        Mode = mode;
        BaseUrl = baseUrl;
        ClientId = clientId;
        ClientSecret = clientSecret;
        ApiKey = apiKey;
        StoreKey = storeKey;
        ExtraCredentials = extraCredentials;
        IsActive = isActive;
        CreatedAt = DateTime.UtcNow;
    }

    public void Update(
        string name,
        string mode,
        string baseUrl,
        SecretValue? clientId,
        SecretValue? clientSecret,
        SecretValue? apiKey,
        SecretValue? storeKey,
        string? extraCredentials,
        bool isActive)
    {
        Name = name;
        Mode = mode;
        BaseUrl = baseUrl;
        ClientId = clientId;
        ClientSecret = clientSecret;
        ApiKey = apiKey;
        StoreKey = storeKey;
        ExtraCredentials = extraCredentials;
        IsActive = isActive;
        UpdatedAt = DateTime.UtcNow;
    }
}