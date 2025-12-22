namespace Payment.Domain.Enums;

/// <summary>
/// Direction of API calls for logging.
/// </summary>
public enum ApiDirection
{
    /// <summary>Incoming API call (from merchants to us)</summary>
    INBOUND,
    
    /// <summary>Outgoing API call (from us to banks/connectors)</summary>
    OUTBOUND
}
