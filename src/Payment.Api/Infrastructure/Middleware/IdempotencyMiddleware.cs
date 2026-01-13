using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Distributed;
using StackExchange.Redis;
using Payment.Contract.Common;

namespace Payment.Api.Infrastructure.Middleware;

public class IdempotencyMiddleware
{
    private readonly RequestDelegate _next;
    private readonly IConnectionMultiplexer _redis;
    private readonly ILogger<IdempotencyMiddleware> _logger;
    private const string IdempotencyHeader = "X-Idempotency-Key";

    public IdempotencyMiddleware(RequestDelegate next, IConnectionMultiplexer redis, ILogger<IdempotencyMiddleware> logger)
    {
        _next = next;
        _redis = redis;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        // Only for POST and PATCH
        if (context.Request.Method != HttpMethods.Post && context.Request.Method != HttpMethods.Patch)
        {
            await _next(context);
            return;
        }

        var traceId = Activity.Current?.Id ?? context.TraceIdentifier;

        if (!context.Request.Headers.TryGetValue(IdempotencyHeader, out var idempotencyKey) || string.IsNullOrWhiteSpace(idempotencyKey))
        {
            context.Response.StatusCode = StatusCodes.Status400BadRequest;
            await context.Response.WriteAsJsonAsync(new PaymentErrorResponse(
                Type: "VALIDATION_ERROR",
                Code: "IDEMPOTENCY_KEY_MISSING",
                Title: "Idempotency Key Missing",
                Status: StatusCodes.Status400BadRequest,
                Detail: "X-Idempotency-Key header is required for this operation.",
                Instance: context.Request.Path,
                TraceId: traceId
            ));
            return;
        }

        var db = _redis.GetDatabase();
        // Assuming single tenant or merchant context is available. For now using global prefix.
        // In real world, we might want to prefix with MerchantId from User/Auth context.
        var cacheKey = $"idempotency:{idempotencyKey}";

        // Read and hash the request body
        context.Request.EnableBuffering();
        var requestBody = await new StreamReader(context.Request.Body).ReadToEndAsync();
        context.Request.Body.Position = 0; // Reset stream position for downstream handlers
        var requestHash = ComputeHash(requestBody);

        // Check if key exists
        var cachedValue = await db.StringGetAsync(cacheKey);
        if (cachedValue.HasValue)
        {
            var record = JsonSerializer.Deserialize<IdempotencyRecord>(cachedValue.ToString());
            
            if (record is null)
            {
                 // Should not happen if Redis data is valid
                await _next(context);
                return;
            }

            // Check if request hash matches - if different request body, reject
            if (!string.IsNullOrEmpty(record.RequestHash) && record.RequestHash != requestHash)
            {
                _logger.LogWarning("Idempotency key {IdempotencyKey} reused with different request body", idempotencyKey);
                context.Response.StatusCode = StatusCodes.Status422UnprocessableEntity;
                await context.Response.WriteAsJsonAsync(new PaymentErrorResponse(
                    Type: "IDEMPOTENCY_KEY_REUSE",
                    Code: "IDEMPOTENCY_MISMATCH",
                    Title: "Idempotency Key Already Used",
                    Status: StatusCodes.Status422UnprocessableEntity,
                    Detail: "This idempotency key has been used with a different request. Please use a new idempotency key for different requests.",
                    Instance: context.Request.Path,
                    TraceId: traceId
                ));
                return;
            }

            if (record.Status == "PROCESSING")
            {
                context.Response.StatusCode = StatusCodes.Status409Conflict;
                await context.Response.WriteAsJsonAsync(new PaymentErrorResponse(
                    Type: "IDEMPOTENCY_CONFLICT",
                    Code: "OPERATION_IN_PROGRESS",
                    Title: "Operation In Progress",
                    Status: StatusCodes.Status409Conflict,
                    Detail: "This operation is currently being processed.",
                    Instance: context.Request.Path,
                    TraceId: traceId
                ));
                return;
            }

            if (record.Status == "COMPLETED")
            {
                _logger.LogInformation("Returning idempotent response for key {IdempotencyKey}", idempotencyKey);
                
                context.Response.StatusCode = record.StatusCode;
                context.Response.ContentType = "application/json"; // Assuming JSON
                context.Response.Headers["X-Idempotency-Replay"] = "true";
                
                if (!string.IsNullOrEmpty(record.Body))
                {
                    await context.Response.WriteAsync(record.Body);
                }
                return;
            }
        }

        // Key doesn't exist, create PROCESSING record with request hash
        // Use SET NX to ensure atomicity
        var processingRecord = new IdempotencyRecord
        {
            Status = "PROCESSING",
            RequestHash = requestHash,
            CreatedAt = DateTime.UtcNow
        };

        var jsonOptions = new JsonSerializerOptions { WriteIndented = false };
        var serializedProcessing = JsonSerializer.Serialize(processingRecord, jsonOptions);

        // Expire in 24 hours
        var success = await db.StringSetAsync(cacheKey, serializedProcessing, TimeSpan.FromHours(24), When.NotExists);

        if (!success)
        {
            // Race condition: someone else inserted the key just now
            // Re-fetch to check if it was same request or different
            var existingValue = await db.StringGetAsync(cacheKey);
            if (existingValue.HasValue)
            {
                var existingRecord = JsonSerializer.Deserialize<IdempotencyRecord>(existingValue.ToString());
                if (existingRecord != null && !string.IsNullOrEmpty(existingRecord.RequestHash) && existingRecord.RequestHash != requestHash)
                {
                    context.Response.StatusCode = StatusCodes.Status422UnprocessableEntity;
                    await context.Response.WriteAsJsonAsync(new PaymentErrorResponse(
                        Type: "IDEMPOTENCY_KEY_REUSE",
                        Code: "IDEMPOTENCY_MISMATCH",
                        Title: "Idempotency Key Already Used",
                        Status: StatusCodes.Status422UnprocessableEntity,
                        Detail: "This idempotency key has been used with a different request. Please use a new idempotency key for different requests.",
                        Instance: context.Request.Path,
                        TraceId: traceId
                    ));
                    return;
                }
            }
            
            context.Response.StatusCode = StatusCodes.Status409Conflict;
             await context.Response.WriteAsJsonAsync(new PaymentErrorResponse(
                Type: "IDEMPOTENCY_CONFLICT",
                Code: "OPERATION_IN_PROGRESS",
                Title: "Operation In Progress",
                Status: StatusCodes.Status409Conflict,
                Detail: "This operation was just started by another request.",
                Instance: context.Request.Path,
                TraceId: traceId
            ));
            return;
        }

        // Capture response
        var originalBodyStream = context.Response.Body;
        using var responseBody = new MemoryStream();
        context.Response.Body = responseBody;

        try
        {
            await _next(context);

            // Read response
            context.Response.Body.Seek(0, SeekOrigin.Begin);
            var responseText = await new StreamReader(context.Response.Body).ReadToEndAsync();
            context.Response.Body.Seek(0, SeekOrigin.Begin);

            // Update Redis Record to COMPLETED with the request hash preserved
            var completedRecord = new IdempotencyRecord
            {
                Status = "COMPLETED",
                StatusCode = context.Response.StatusCode,
                Body = responseText,
                RequestHash = requestHash,
                CreatedAt = DateTime.UtcNow
            };

            await db.StringSetAsync(cacheKey, JsonSerializer.Serialize(completedRecord, jsonOptions), TimeSpan.FromHours(24));

            await responseBody.CopyToAsync(originalBodyStream);
        }
        catch (Exception ex)
        {
            // Only delete idempotency key for transient errors that should be retried
            // DbUpdateConcurrencyException means another request already completed the operation
            // In that case, keep the key to prevent duplicate processing
            var isTransientError = ex is TimeoutException 
                                || ex is OperationCanceledException
                                || (ex.InnerException is TimeoutException);
            
            if (isTransientError)
            {
                _logger.LogWarning(ex, "Transient error occurred, removing idempotency key for retry: {Key}", cacheKey);
                await db.KeyDeleteAsync(cacheKey);
            }
            else
            {
                // For DbUpdateConcurrencyException and other non-transient errors,
                // mark as FAILED but don't delete - prevents retry loops
                _logger.LogWarning(ex, "Non-transient error occurred, marking idempotency key as failed: {Key}", cacheKey);
                var failedRecord = new IdempotencyRecord
                {
                    Status = "FAILED",
                    StatusCode = 500,
                    Body = JsonSerializer.Serialize(new { error = ex.Message }),
                    RequestHash = requestHash,
                    CreatedAt = DateTime.UtcNow
                };
                await db.StringSetAsync(cacheKey, JsonSerializer.Serialize(failedRecord, jsonOptions), TimeSpan.FromHours(1));
            }
            
            throw; // Re-throw for global handler
        }
        finally
        {
             context.Response.Body = originalBodyStream;
        }
    }

    private static string ComputeHash(string input)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(input));
        return Convert.ToHexString(bytes);
    }
}

public class IdempotencyRecord
{
    public string Status { get; set; } = string.Empty; // PROCESSING, COMPLETED
    public int StatusCode { get; set; }
    public string? Body { get; set; }
    public string? RequestHash { get; set; }
    public DateTime CreatedAt { get; set; }
}
