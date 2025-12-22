namespace Payment.Domain.Enums;

/// <summary>
/// Connector operational mode for bank integrations.
/// </summary>
public enum ConnectorMode
{
    /// <summary>Test/Sandbox environment</summary>
    Test = 0,
    
    /// <summary>Production/Live environment</summary>
    Production = 1
}
