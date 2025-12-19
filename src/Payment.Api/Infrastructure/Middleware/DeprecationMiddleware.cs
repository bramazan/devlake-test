using System.Linq;
using Asp.Versioning;
using Payment.Api.Infrastructure.Attributes;
using Payment.Infrastructure.Logging;

namespace Payment.Api.Infrastructure.Middleware;

/// <summary>
/// Middleware that injects deprecation headers for deprecated API endpoints.
/// </summary>
/// <remarks>
/// This middleware reads endpoint metadata to determine if an endpoint is deprecated
/// and adds the appropriate HTTP headers (Deprecation, Sunset) to the response.
/// It also logs warnings when deprecated endpoints are accessed.
/// </remarks>
public class DeprecationMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<DeprecationMiddleware> _logger;

    public DeprecationMiddleware(RequestDelegate next, ILogger<DeprecationMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        // Execute the rest of the pipeline first
        await _next(context);

        // After the endpoint has been executed, check for deprecation metadata
        var endpoint = context.GetEndpoint();
        if (endpoint == null)
        {
            return;
        }

        // Check if the endpoint is deprecated
        var apiVersionMetadata = endpoint.Metadata.GetMetadata<ApiVersionMetadata>();
        if (apiVersionMetadata == null)
        {
            return;
        }

        // Check if any of the supported versions are deprecated
        // Try both Map() approach and direct model check for compatibility
        bool isDeprecated = false;
        
        // First try the Map approach (for real runtime scenarios)
        var mappedVersions = apiVersionMetadata.Map(ApiVersionMapping.Explicit | ApiVersionMapping.Implicit);
        if (mappedVersions.DeprecatedApiVersions.Any())
        {
            isDeprecated = true;
        }
        
        // Also check the direct model (for test scenarios where metadata is constructed directly)
        if (!isDeprecated && !apiVersionMetadata.IsApiVersionNeutral)
        {
            // Access the deprecated versions from the mapped model's source
            var model = apiVersionMetadata.Map(ApiVersionMapping.Explicit);
            isDeprecated = model.DeprecatedApiVersions.Any();
        }

        if (!isDeprecated)
        {
            return;
        }

        // Add Deprecation header
        context.Response.Headers.TryAdd("Deprecation", "true");

        // Check for Sunset attribute
        var sunsetAttribute = endpoint.Metadata.GetMetadata<SunsetAttribute>();
        if (sunsetAttribute != null)
        {
            // Format date as RFC 1123 (HTTP date format)
            var sunsetDateString = sunsetAttribute.SunsetDate.ToUniversalTime().ToString("R");
            context.Response.Headers.TryAdd("Sunset", sunsetDateString);

            // Log warning with sunset date
            _logger.LogWarning(
                "Deprecated endpoint accessed: {Path} (Method: {Method}), Sunset: {SunsetDate}, CorrelationId: {CorrelationId}",
                context.Request.Path,
                context.Request.Method,
                sunsetAttribute.SunsetDate.ToString("yyyy-MM-dd"),
                CorrelationIdContext.CorrelationId);
        }
        else
        {
            // Log warning without sunset date
            _logger.LogWarning(
                "Deprecated endpoint accessed: {Path} (Method: {Method}), CorrelationId: {CorrelationId}",
                context.Request.Path,
                context.Request.Method,
                CorrelationIdContext.CorrelationId);
        }
    }
}
