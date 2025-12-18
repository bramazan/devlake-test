namespace Payment.Application.Interfaces;

/// <summary>
/// Service for managing API rate limiting.
/// </summary>
public interface IRateLimitService
{
    /// <summary>
    /// Checks if a request is allowed based on rate limit policies.
    /// </summary>
    /// <param name="merchantId">The merchant identifier.</param>
    /// <param name="ipAddress">The client IP address.</param>
    /// <param name="endpoint">The endpoint being accessed.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Rate limit check result.</returns>
    Task<RateLimitResult> CheckRateLimitAsync(
        string merchantId,
        string ipAddress,
        string endpoint,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Checks if an IP address is whitelisted.
    /// </summary>
    /// <param name="ipAddress">The IP address to check.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>True if whitelisted, false otherwise.</returns>
    Task<bool> IsWhitelistedAsync(string ipAddress, CancellationToken cancellationToken = default);

    /// <summary>
    /// Checks if an IP address is blacklisted.
    /// </summary>
    /// <param name="ipAddress">The IP address to check.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>True if blacklisted, false otherwise.</returns>
    Task<bool> IsBlacklistedAsync(string ipAddress, CancellationToken cancellationToken = default);
}

/// <summary>
/// Result of a rate limit check.
/// </summary>
public record RateLimitResult
{
    /// <summary>
    /// Whether the request is allowed.
    /// </summary>
    public bool IsAllowed { get; init; }

    /// <summary>
    /// The rate limit (requests per minute).
    /// </summary>
    public int Limit { get; init; }

    /// <summary>
    /// Remaining requests in the current window.
    /// </summary>
    public int Remaining { get; init; }

    /// <summary>
    /// When the rate limit window resets.
    /// </summary>
    public DateTimeOffset ResetTime { get; init; }

    /// <summary>
    /// Seconds to wait before retrying (if limit exceeded).
    /// </summary>
    public int RetryAfterSeconds { get; init; }
}
