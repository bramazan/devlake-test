using System.Net;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Distributed;
using StackExchange.Redis;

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

        if (!context.Request.Headers.TryGetValue(IdempotencyHeader, out var idempotencyKey) || string.IsNullOrWhiteSpace(idempotencyKey))
        {
            context.Response.StatusCode = StatusCodes.Status400BadRequest;
            await context.Response.WriteAsJsonAsync(new ProblemDetails
            {
                Type = "VALIDATION_ERROR",
                Title = "Idempotency Key Missing",
                Status = StatusCodes.Status400BadRequest,
                Detail = "X-Idempotency-Key header is required for this operation."
            });
            return;
        }

        var db = _redis.GetDatabase();
        // Assuming single tenant or merchant context is available. For now using global prefix.
        // In real world, we might want to prefix with MerchantId from User/Auth context.
        var cacheKey = $"idempotency:{idempotencyKey}";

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

            if (record.Status == "PROCESSING")
            {
                context.Response.StatusCode = StatusCodes.Status409Conflict;
                await context.Response.WriteAsJsonAsync(new ProblemDetails
                {
                    Type = "IDEMPOTENCY_CONFLICT",
                    Title = "Operation In Progress",
                    Status = StatusCodes.Status409Conflict,
                    Detail = "This operation is currently being processed."
                });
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

        // Key doesn't exist, create PROCESSING record
        // Use SET NX to ensure atomicity
        var processingRecord = new IdempotencyRecord
        {
            Status = "PROCESSING",
            CreatedAt = DateTime.UtcNow
        };

        var jsonOptions = new JsonSerializerOptions { WriteIndented = false };
        var serializedProcessing = JsonSerializer.Serialize(processingRecord, jsonOptions);

        // Expire in 24 hours
        var success = await db.StringSetAsync(cacheKey, serializedProcessing, TimeSpan.FromHours(24), When.NotExists);

        if (!success)
        {
            // Race condition: someone else inserted the key just now
            context.Response.StatusCode = StatusCodes.Status409Conflict;
             await context.Response.WriteAsJsonAsync(new ProblemDetails
            {
                Type = "IDEMPOTENCY_CONFLICT",
                Title = "Operation In Progress",
                Status = StatusCodes.Status409Conflict,
                Detail = "This operation was just started by another request."
            });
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

            // Update Redis Record to COMPLETED
            // Only if 2xx or maybe determined by business logic. Usually we cache result regardless.
            // But we might not want to cache 500 errors as idempotent forever? 
            // Standard approach: Cache the result.
            
            var completedRecord = new IdempotencyRecord
            {
                Status = "COMPLETED",
                StatusCode = context.Response.StatusCode,
                Body = responseText,
                CreatedAt = DateTime.UtcNow
            };

            await db.StringSetAsync(cacheKey, JsonSerializer.Serialize(completedRecord, jsonOptions), TimeSpan.FromHours(24));

            await responseBody.CopyToAsync(originalBodyStream);
        }
        catch (Exception)
        {
            // If exception occurs, delete the key so it can be retried?
            // Or leave it as processing (will expire)? 
            // Better to remove it to allow immediate retry.
            await db.KeyDeleteAsync(cacheKey);
            throw; // Re-throw for global handler
        }
        finally
        {
             context.Response.Body = originalBodyStream;
        }
    }
}

public class IdempotencyRecord
{
    public string Status { get; set; } = string.Empty; // PROCESSING, COMPLETED
    public int StatusCode { get; set; }
    public string? Body { get; set; }
    public DateTime CreatedAt { get; set; }
}
