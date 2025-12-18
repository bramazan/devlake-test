namespace Payment.Application.Options;

/// <summary>
/// Configuration options for API rate limiting.
/// </summary>
public class RateLimitOptions
{
    /// <summary>
    /// Configuration section name.
    /// </summary>
    public const string SectionName = "RateLimit";

    /// <summary>
    /// Whether rate limiting is enabled.
    /// </summary>
    public bool Enabled { get; set; } = true;

    /// <summary>
    /// Rate limits per merchant tier (requests per minute).
    /// </summary>
    public Dictionary<string, int> MerchantTierLimits { get; set; } = new()
    {
        { "Basic", 100 },
        { "Pro", 500 },
        { "Enterprise", 2000 }
    };

    /// <summary>
    /// Default IP-based rate limit (requests per minute).
    /// </summary>
    public int DefaultIpLimit { get; set; } = 1000;

    /// <summary>
    /// Endpoint-specific rate limit overrides (requests per minute).
    /// </summary>
    public Dictionary<string, int> EndpointLimits { get; set; } = new();

    /// <summary>
    /// Whitelisted IP addresses (CIDR notation supported).
    /// </summary>
    public List<string> WhitelistedIps { get; set; } = new();

    /// <summary>
    /// Blacklisted IP addresses (CIDR notation supported).
    /// </summary>
    public List<string> BlacklistedIps { get; set; } = new();

    /// <summary>
    /// Burst multiplier for token bucket algorithm.
    /// Allows burst traffic up to (Limit * BurstMultiplier).
    /// </summary>
    public int BurstMultiplier { get; set; } = 2;

    /// <summary>
    /// Redis key prefix for rate limit data.
    /// </summary>
    public string RedisKeyPrefix { get; set; } = "ratelimit";

    /// <summary>
    /// Circuit breaker: number of failures before opening circuit.
    /// </summary>
    public int CircuitBreakerFailureThreshold { get; set; } = 3;

    /// <summary>
    /// Circuit breaker: duration to keep circuit open (seconds).
    /// </summary>
    public int CircuitBreakerDurationSeconds { get; set; } = 30;
}
