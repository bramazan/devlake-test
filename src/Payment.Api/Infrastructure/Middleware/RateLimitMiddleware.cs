using System.Net;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Payment.Application.Options;
using Payment.Application.Interfaces;

namespace Payment.Api.Infrastructure.Middleware;

/// <summary>
/// Middleware for enforcing API rate limits.
/// </summary>
public class RateLimitMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<RateLimitMiddleware> _logger;
    private readonly RateLimitOptions _options;

    public RateLimitMiddleware(
        RequestDelegate next,
        ILogger<RateLimitMiddleware> logger,
        IOptions<RateLimitOptions> options)
    {
        _next = next ?? throw new ArgumentNullException(nameof(next));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _options = options?.Value ?? throw new ArgumentNullException(nameof(options));
    }

    public async Task InvokeAsync(HttpContext context, IRateLimitService rateLimitService)
    {
        if (!_options.Enabled)
        {
            await _next(context);
            return;
        }

        // Extract merchant ID from claims (set by authentication middleware)
        var merchantId = context.User?.FindFirst("merchant_id")?.Value ?? "anonymous";

        // Extract IP address
        var ipAddress = GetClientIpAddress(context);

        // Get endpoint path
        var endpoint = context.Request.Path.Value ?? "/";

        // Check rate limit
        var result = await rateLimitService.CheckRateLimitAsync(
            merchantId,
            ipAddress,
            endpoint,
            context.RequestAborted);

        // Inject rate limit headers
        context.Response.Headers["X-RateLimit-Limit"] = result.Limit.ToString();
        context.Response.Headers["X-RateLimit-Remaining"] = result.Remaining.ToString();
        context.Response.Headers["X-RateLimit-Reset"] = result.ResetTime.ToUnixTimeSeconds().ToString();

        if (!result.IsAllowed)
        {
            // Rate limit exceeded - return 429
            context.Response.StatusCode = StatusCodes.Status429TooManyRequests;
            context.Response.Headers["Retry-After"] = result.RetryAfterSeconds.ToString();
            context.Response.ContentType = "application/problem+json";

            var correlationId = context.TraceIdentifier;

            var problemDetails = new
            {
                type = "RATE_LIMIT_EXCEEDED",
                title = "Rate Limit Exceeded",
                status = 429,
                detail = $"You have exceeded the rate limit of {result.Limit} requests per minute. Please retry after {result.RetryAfterSeconds} seconds.",
                correlationId = correlationId,
                retryAfter = result.RetryAfterSeconds
            };

            await context.Response.WriteAsJsonAsync(problemDetails, 
                new System.Text.Json.JsonSerializerOptions(), 
                "application/problem+json",
                context.RequestAborted);

            _logger.LogWarning(
                "Rate limit exceeded: Merchant={MerchantId}, Endpoint={Endpoint}, CorrelationId={CorrelationId}",
                merchantId, endpoint, correlationId);

            return;
        }

        // Rate limit check passed - continue to next middleware
        await _next(context);
    }

    private static string GetClientIpAddress(HttpContext context)
    {
        // Check X-Forwarded-For header (for load balancers/proxies)
        var forwardedFor = context.Request.Headers["X-Forwarded-For"].FirstOrDefault();
        if (!string.IsNullOrWhiteSpace(forwardedFor))
        {
            // Take the first IP in the chain
            var ips = forwardedFor.Split(',', StringSplitOptions.RemoveEmptyEntries);
            if (ips.Length > 0)
            {
                return ips[0].Trim();
            }
        }

        // Check X-Real-IP header
        var realIp = context.Request.Headers["X-Real-IP"].FirstOrDefault();
        if (!string.IsNullOrWhiteSpace(realIp))
        {
            return realIp.Trim();
        }

        // Fallback to connection remote IP
        return context.Connection.RemoteIpAddress?.ToString() ?? "unknown";
    }
}
