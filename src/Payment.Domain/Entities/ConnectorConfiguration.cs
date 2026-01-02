using Payment.Domain.Common;
using Payment.Domain.Enums;

namespace Payment.Domain.Entities;

/// <summary>
/// Bank credentials and endpoints. Belongs to PF, not to merchants.
/// </summary>
public class ConnectorConfiguration : BaseEntity, IAggregateRoot
{
    public Guid ConnectorId { get; private set; }
    
    public string Name { get; private set; } = string.Empty;
    public ConnectorMode Mode { get; private set; } = ConnectorMode.Test;
    
    // Credentials (should be encrypted at rest)
    public string? ApiKey { get; private set; }
    public string? SecretKey { get; private set; }
    public string? Username { get; private set; }
    public string? Password { get; private set; }
    public string? TerminalId { get; private set; }
    public string? StoreId { get; private set; }

    // Endpoint URLs
    public string? ApiEndpointUrl { get; private set; }
    public string? ThreeDSecureEndpointUrl { get; private set; }

    // Flexible field for bank-specific parameters
    public string? ExtraCredentials { get; private set; }  // JSONB
    
    public bool IsActive { get; private set; } = true;
    
    // Navigation
    public Connector Connector { get; private set; } = null!;

    protected ConnectorConfiguration() { } // For EF Core

    public ConnectorConfiguration(
        Guid connectorId,
        string name,
        ConnectorMode mode,
        string? apiKey = null,
        string? secretKey = null,
        string? username = null,
        string? password = null,
        string? terminalId = null,
        string? storeId = null,
        string? apiEndpointUrl = null,
        string? threeDSecureEndpointUrl = null,
        string? extraCredentials = null,
        bool isActive = true)
    {
        ConnectorId = connectorId;
        Name = name;
        Mode = mode;
        ApiKey = apiKey;
        SecretKey = secretKey;
        Username = username;
        Password = password;
        TerminalId = terminalId;
        StoreId = storeId;
        ApiEndpointUrl = apiEndpointUrl;
        ThreeDSecureEndpointUrl = threeDSecureEndpointUrl;
        ExtraCredentials = extraCredentials;
        IsActive = isActive;
    }

    public void Update(
        string name,
        ConnectorMode mode,
        string? apiKey,
        string? secretKey,
        string? username,
        string? password,
        string? terminalId,
        string? storeId,
        string? apiEndpointUrl,
        string? threeDSecureEndpointUrl,
        string? extraCredentials,
        bool isActive)
    {
        Name = name;
        Mode = mode;
        ApiKey = apiKey;
        SecretKey = secretKey;
        Username = username;
        Password = password;
        TerminalId = terminalId;
        StoreId = storeId;
        ApiEndpointUrl = apiEndpointUrl;
        ThreeDSecureEndpointUrl = threeDSecureEndpointUrl;
        ExtraCredentials = extraCredentials;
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