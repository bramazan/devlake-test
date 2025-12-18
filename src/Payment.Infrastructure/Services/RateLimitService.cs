using System.Net;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Payment.Application.Options;
using Payment.Application.Interfaces;
using Polly;
using Polly.CircuitBreaker;

namespace Payment.Infrastructure.Services;

/// <summary>
/// Implementation of rate limiting service using token bucket algorithm.
/// </summary>
public class RateLimitService : IRateLimitService
{
    private readonly IDistributedCache _distributedCache;
    private readonly IMemoryCache _memoryCache;
    private readonly ILogger<RateLimitService> _logger;
    private readonly RateLimitOptions _options;
    private readonly AsyncCircuitBreakerPolicy _circuitBreakerPolicy;

    public RateLimitService(
        IDistributedCache distributedCache,
        IMemoryCache memoryCache,
        ILogger<RateLimitService> logger,
        IOptions<RateLimitOptions> options)
    {
        _distributedCache = distributedCache ?? throw new ArgumentNullException(nameof(distributedCache));
        _memoryCache = memoryCache ?? throw new ArgumentNullException(nameof(memoryCache));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _options = options?.Value ?? throw new ArgumentNullException(nameof(options));

        // Configure circuit breaker for Redis failures
        _circuitBreakerPolicy = Policy
            .Handle<Exception>()
            .CircuitBreakerAsync(
                exceptionsAllowedBeforeBreaking: _options.CircuitBreakerFailureThreshold,
                durationOfBreak: TimeSpan.FromSeconds(_options.CircuitBreakerDurationSeconds),
                onBreak: (exception, duration) =>
                {
                    _logger.LogWarning(exception,
                        "Redis circuit breaker opened. Falling back to in-memory cache for {Duration}s",
                        duration.TotalSeconds);
                },
                onReset: () =>
                {
                    _logger.LogInformation("Redis circuit breaker reset. Resuming normal operation");
                });
    }

    public async Task<RateLimitResult> CheckRateLimitAsync(
        string merchantId,
        string ipAddress,
        string endpoint,
        CancellationToken cancellationToken = default)
    {
        if (!_options.Enabled)
        {
            return CreateAllowedResult(int.MaxValue);
        }

        // Check blacklist first
        if (await IsBlacklistedAsync(ipAddress, cancellationToken))
        {
            _logger.LogWarning("Blacklisted IP attempted access: {IpAddress}", MaskIpAddress(ipAddress));
            return CreateDeniedResult(0);
        }

        // Check whitelist
        if (await IsWhitelistedAsync(ipAddress, cancellationToken))
        {
            _logger.LogDebug("Whitelisted IP bypassing rate limit: {IpAddress}", MaskIpAddress(ipAddress));
            return CreateAllowedResult(int.MaxValue);
        }

        // Determine rate limit based on merchant tier
        var limit = GetRateLimitForMerchant(merchantId, endpoint);
        var maxTokens = limit * _options.BurstMultiplier;

        // Check rate limit using token bucket algorithm
        try
        {
            var result = await _circuitBreakerPolicy.ExecuteAsync(async () =>
                await CheckRateLimitInRedisAsync(merchantId, ipAddress, limit, maxTokens, cancellationToken));

            return result;
        }
        catch (BrokenCircuitException)
        {
            _logger.LogWarning("Circuit breaker is open. Using in-memory fallback for rate limiting");
            return await CheckRateLimitInMemoryAsync(merchantId, ipAddress, limit, maxTokens);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error checking rate limit. Failing open (allowing request)");
            return CreateAllowedResult(limit);
        }
    }

    public async Task<bool> IsWhitelistedAsync(string ipAddress, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(ipAddress))
            return false;

        try
        {
            // Check in-memory cache first
            var cacheKey = $"whitelist:{ipAddress}";
            if (_memoryCache.TryGetValue(cacheKey, out bool cachedResult))
            {
                return cachedResult;
            }

            // Check configuration
            var isWhitelisted = _options.WhitelistedIps.Any(whitelistedIp =>
                IsIpInRange(ipAddress, whitelistedIp));

            // Cache result for 5 minutes
            _memoryCache.Set(cacheKey, isWhitelisted, TimeSpan.FromMinutes(5));

            return isWhitelisted;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error checking whitelist for IP: {IpAddress}", MaskIpAddress(ipAddress));
            return false;
        }
    }

    public async Task<bool> IsBlacklistedAsync(string ipAddress, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(ipAddress))
            return false;

        try
        {
            // Check in-memory cache first
            var cacheKey = $"blacklist:{ipAddress}";
            if (_memoryCache.TryGetValue(cacheKey, out bool cachedResult))
            {
                return cachedResult;
            }

            // Check Redis for dynamic blacklist
            var redisKey = $"{_options.RedisKeyPrefix}:blacklist:{ipAddress}";
            var blacklistValue = await _distributedCache.GetStringAsync(redisKey, cancellationToken);

            var isBlacklisted = blacklistValue != null || _options.BlacklistedIps.Any(blacklistedIp =>
                IsIpInRange(ipAddress, blacklistedIp));

            // Cache result for 1 minute
            _memoryCache.Set(cacheKey, isBlacklisted, TimeSpan.FromMinutes(1));

            return isBlacklisted;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error checking blacklist for IP: {IpAddress}", MaskIpAddress(ipAddress));
            return false;
        }
    }

    private async Task<RateLimitResult> CheckRateLimitInRedisAsync(
        string merchantId,
        string ipAddress,
        int limit,
        int maxTokens,
        CancellationToken cancellationToken)
    {
        var now = DateTimeOffset.UtcNow;
        var currentWindow = GetCurrentWindow(now);
        var resetTime = GetResetTime(now);

        // Use merchant-based key (primary rate limit)
        var redisKey = $"{_options.RedisKeyPrefix}:merchant:{merchantId}:{currentWindow}";

        // Get current token count
        var currentTokensStr = await _distributedCache.GetStringAsync(redisKey, cancellationToken);
        var currentTokens = string.IsNullOrEmpty(currentTokensStr) ? maxTokens : int.Parse(currentTokensStr);

        // Token bucket algorithm: Check if we have enough tokens
        if (currentTokens >= 1)
        {
            // Consume one token
            var newTokens = currentTokens - 1;
            await _distributedCache.SetStringAsync(
                redisKey,
                newTokens.ToString(),
                new DistributedCacheEntryOptions
                {
                    AbsoluteExpiration = resetTime
                },
                cancellationToken);

            return new RateLimitResult
            {
                IsAllowed = true,
                Limit = limit,
                Remaining = newTokens,
                ResetTime = resetTime,
                RetryAfterSeconds = 0
            };
        }
        else
        {
            // Rate limit exceeded
            var retryAfterSeconds = (int)(resetTime - now).TotalSeconds;

            _logger.LogWarning(
                "Rate limit exceeded: Merchant={MerchantId}, IP={IpAddress}, Limit={Limit}, RetryAfter={RetryAfter}s",
                merchantId, MaskIpAddress(ipAddress), limit, retryAfterSeconds);

            return new RateLimitResult
            {
                IsAllowed = false,
                Limit = limit,
                Remaining = 0,
                ResetTime = resetTime,
                RetryAfterSeconds = retryAfterSeconds
            };
        }
    }

    private Task<RateLimitResult> CheckRateLimitInMemoryAsync(
        string merchantId,
        string ipAddress,
        int limit,
        int maxTokens)
    {
        var now = DateTimeOffset.UtcNow;
        var currentWindow = GetCurrentWindow(now);
        var resetTime = GetResetTime(now);

        var cacheKey = $"ratelimit:merchant:{merchantId}:{currentWindow}";

        // Get or create token count in memory cache
        var currentTokens = _memoryCache.GetOrCreate(cacheKey, entry =>
        {
            entry.AbsoluteExpiration = resetTime;
            return maxTokens;
        });

        if (currentTokens >= 1)
        {
            // Consume one token
            var newTokens = currentTokens - 1;
            _memoryCache.Set(cacheKey, newTokens, resetTime);

            return Task.FromResult(new RateLimitResult
            {
                IsAllowed = true,
                Limit = limit,
                Remaining = newTokens,
                ResetTime = resetTime,
                RetryAfterSeconds = 0
            });
        }
        else
        {
            var retryAfterSeconds = (int)(resetTime - now).TotalSeconds;

            _logger.LogWarning(
                "Rate limit exceeded (in-memory): Merchant={MerchantId}, IP={IpAddress}, Limit={Limit}",
                merchantId, MaskIpAddress(ipAddress), limit);

            return Task.FromResult(new RateLimitResult
            {
                IsAllowed = false,
                Limit = limit,
                Remaining = 0,
                ResetTime = resetTime,
                RetryAfterSeconds = retryAfterSeconds
            });
        }
    }

    private int GetRateLimitForMerchant(string merchantId, string endpoint)
    {
        // Check endpoint-specific limits first
        if (_options.EndpointLimits.TryGetValue(endpoint, out var endpointLimit))
        {
            return endpointLimit;
        }

        // TODO: In future, fetch merchant tier from database
        // For now, use default tier-based limits
        // This is a placeholder - in production, you'd query the Merchant entity
        var tier = "Pro"; // Default tier

        if (_options.MerchantTierLimits.TryGetValue(tier, out var tierLimit))
        {
            return tierLimit;
        }

        // Fallback to Basic tier
        return _options.MerchantTierLimits.GetValueOrDefault("Basic", 100);
    }

    private static long GetCurrentWindow(DateTimeOffset now)
    {
        // Round to current minute
        return new DateTimeOffset(now.Year, now.Month, now.Day, now.Hour, now.Minute, 0, now.Offset)
            .ToUnixTimeSeconds();
    }

    private static DateTimeOffset GetResetTime(DateTimeOffset now)
    {
        // Reset at the start of next minute
        return new DateTimeOffset(now.Year, now.Month, now.Day, now.Hour, now.Minute, 0, now.Offset)
            .AddMinutes(1);
    }

    private static RateLimitResult CreateAllowedResult(int limit)
    {
        return new RateLimitResult
        {
            IsAllowed = true,
            Limit = limit,
            Remaining = limit,
            ResetTime = DateTimeOffset.UtcNow.AddMinutes(1),
            RetryAfterSeconds = 0
        };
    }

    private static RateLimitResult CreateDeniedResult(int limit)
    {
        return new RateLimitResult
        {
            IsAllowed = false,
            Limit = limit,
            Remaining = 0,
            ResetTime = DateTimeOffset.UtcNow.AddMinutes(1),
            RetryAfterSeconds = 60
        };
    }

    private static bool IsIpInRange(string ipAddress, string cidrOrIp)
    {
        try
        {
            // Simple exact match for now
            // TODO: Implement CIDR range matching for production
            return ipAddress.Equals(cidrOrIp, StringComparison.OrdinalIgnoreCase);
        }
        catch
        {
            return false;
        }
    }

    private static string MaskIpAddress(string ipAddress)
    {
        // GDPR/KVKK compliance: Mask last octet
        if (string.IsNullOrWhiteSpace(ipAddress))
            return "unknown";

        var parts = ipAddress.Split('.');
        if (parts.Length == 4)
        {
            return $"{parts[0]}.{parts[1]}.{parts[2]}.0";
        }

        return "masked";
    }
}
