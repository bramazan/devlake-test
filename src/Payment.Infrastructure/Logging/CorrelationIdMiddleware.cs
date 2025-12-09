using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Serilog.Context;

namespace Payment.Infrastructure.Logging;

/// <summary>
/// Middleware that handles correlation ID management for distributed tracing.
/// Extracts correlation ID from incoming request headers or generates a new one,
/// stores it in AsyncLocal context, and includes it in response headers.
/// </summary>
public class CorrelationIdMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<CorrelationIdMiddleware> _logger;

    /// <summary>
    /// Header name for correlation ID.
    /// </summary>
    public const string CorrelationIdHeader = "X-Correlation-Id";

    /// <summary>
    /// Alternative header name for request ID (fallback).
    /// </summary>
    public const string RequestIdHeader = "X-Request-Id";

    /// <summary>
    /// Header name for span ID.
    /// </summary>
    public const string SpanIdHeader = "X-Span-Id";

    /// <summary>
    /// Creates a new instance of CorrelationIdMiddleware.
    /// </summary>
    /// <param name="next">The next middleware in the pipeline.</param>
    /// <param name="logger">The logger instance.</param>
    public CorrelationIdMiddleware(RequestDelegate next, ILogger<CorrelationIdMiddleware> logger)
    {
        _next = next ?? throw new ArgumentNullException(nameof(next));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <summary>
    /// Processes the HTTP request and manages correlation ID.
    /// </summary>
    /// <param name="context">The HTTP context.</param>
    public async Task InvokeAsync(HttpContext context)
    {
        // Try to get correlation ID from request headers
        var correlationId = GetCorrelationIdFromRequest(context);
        var spanId = GetSpanIdFromRequest(context);

        // Set the correlation ID in the AsyncLocal context
        CorrelationIdContext.Set(correlationId, spanId);

        // Add correlation ID to response headers
        context.Response.OnStarting(() =>
        {
            if (!context.Response.Headers.ContainsKey(CorrelationIdHeader))
            {
                context.Response.Headers[CorrelationIdHeader] = CorrelationIdContext.CorrelationId;
            }

            if (!context.Response.Headers.ContainsKey(SpanIdHeader) && !string.IsNullOrEmpty(CorrelationIdContext.SpanId))
            {
                context.Response.Headers[SpanIdHeader] = CorrelationIdContext.SpanId;
            }

            return Task.CompletedTask;
        });

        // Push correlation ID to Serilog LogContext so all logs in this request include it
        using (LogContext.PushProperty("CorrelationId", CorrelationIdContext.CorrelationId))
        using (LogContext.PushProperty("SpanId", CorrelationIdContext.SpanId))
        {
            try
            {
                _logger.LogDebug("Request started with CorrelationId: {CorrelationId}, SpanId: {SpanId}",
                    CorrelationIdContext.CorrelationId,
                    CorrelationIdContext.SpanId);

                await _next(context);

                _logger.LogDebug("Request completed with CorrelationId: {CorrelationId}, StatusCode: {StatusCode}",
                    CorrelationIdContext.CorrelationId,
                    context.Response.StatusCode);
            }
            finally
            {
                // Clear the context after request processing
                CorrelationIdContext.Clear();
            }
        }
    }

    /// <summary>
    /// Extracts correlation ID from request headers or generates a new one.
    /// </summary>
    private static string GetCorrelationIdFromRequest(HttpContext context)
    {
        // Try X-Correlation-Id header first
        if (context.Request.Headers.TryGetValue(CorrelationIdHeader, out var correlationIdValues) &&
            !string.IsNullOrWhiteSpace(correlationIdValues.FirstOrDefault()))
        {
            return correlationIdValues.First()!;
        }

        // Try X-Request-Id as fallback
        if (context.Request.Headers.TryGetValue(RequestIdHeader, out var requestIdValues) &&
            !string.IsNullOrWhiteSpace(requestIdValues.FirstOrDefault()))
        {
            return requestIdValues.First()!;
        }

        // Try TraceIdentifier from HttpContext
        if (!string.IsNullOrWhiteSpace(context.TraceIdentifier))
        {
            return context.TraceIdentifier;
        }

        // Generate a new correlation ID
        return CorrelationIdContext.GenerateCorrelationId();
    }

    /// <summary>
    /// Extracts span ID from request headers or generates a new one.
    /// </summary>
    private static string GetSpanIdFromRequest(HttpContext context)
    {
        // Try X-Span-Id header first
        if (context.Request.Headers.TryGetValue(SpanIdHeader, out var spanIdValues) &&
            !string.IsNullOrWhiteSpace(spanIdValues.FirstOrDefault()))
        {
            return spanIdValues.First()!;
        }

        // Generate a new span ID
        return CorrelationIdContext.GenerateSpanId();
    }
}

/// <summary>
/// Extension methods for CorrelationIdMiddleware.
/// </summary>
public static class CorrelationIdMiddlewareExtensions
{
    /// <summary>
    /// Adds the CorrelationIdMiddleware to the application pipeline.
    /// </summary>
    /// <param name="builder">The application builder.</param>
    /// <returns>The application builder for chaining.</returns>
    public static IApplicationBuilder UseCorrelationId(this IApplicationBuilder builder)
    {
        return builder.UseMiddleware<CorrelationIdMiddleware>();
    }
}