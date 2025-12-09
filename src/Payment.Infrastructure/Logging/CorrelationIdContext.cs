namespace Payment.Infrastructure.Logging;

/// <summary>
/// Thread-safe correlation context using AsyncLocal for distributed tracing.
/// Stores CorrelationId and SpanId across async operations.
/// </summary>
public static class CorrelationIdContext
{
    private static readonly AsyncLocal<string?> _correlationId = new();
    private static readonly AsyncLocal<string?> _spanId = new();
    private static readonly AsyncLocal<string?> _parentSpanId = new();

    /// <summary>
    /// Gets or sets the current correlation ID.
    /// This ID is used to trace requests across multiple services.
    /// </summary>
    public static string? CorrelationId
    {
        get => _correlationId.Value;
        set => _correlationId.Value = value;
    }

    /// <summary>
    /// Gets or sets the current span ID.
    /// This ID represents the current unit of work within a trace.
    /// </summary>
    public static string? SpanId
    {
        get => _spanId.Value;
        set => _spanId.Value = value;
    }

    /// <summary>
    /// Gets or sets the parent span ID.
    /// This ID represents the parent unit of work that initiated the current span.
    /// </summary>
    public static string? ParentSpanId
    {
        get => _parentSpanId.Value;
        set => _parentSpanId.Value = value;
    }

    /// <summary>
    /// Generates a new unique correlation ID.
    /// </summary>
    /// <returns>A new GUID string without dashes.</returns>
    public static string GenerateCorrelationId()
    {
        return Guid.NewGuid().ToString("N");
    }

    /// <summary>
    /// Generates a new unique span ID.
    /// </summary>
    /// <returns>A 16-character hexadecimal string.</returns>
    public static string GenerateSpanId()
    {
        return Guid.NewGuid().ToString("N")[..16];
    }

    /// <summary>
    /// Sets the correlation context with new values.
    /// </summary>
    /// <param name="correlationId">The correlation ID to set. If null, a new one will be generated.</param>
    /// <param name="spanId">The span ID to set. If null, a new one will be generated.</param>
    /// <param name="parentSpanId">The parent span ID to set.</param>
    public static void Set(string? correlationId = null, string? spanId = null, string? parentSpanId = null)
    {
        CorrelationId = correlationId ?? GenerateCorrelationId();
        SpanId = spanId ?? GenerateSpanId();
        ParentSpanId = parentSpanId;
    }

    /// <summary>
    /// Clears all context values.
    /// </summary>
    public static void Clear()
    {
        _correlationId.Value = null;
        _spanId.Value = null;
        _parentSpanId.Value = null;
    }

    /// <summary>
    /// Creates a new span within the current correlation context.
    /// The current span becomes the parent span.
    /// </summary>
    /// <returns>A disposable scope that restores the previous span when disposed.</returns>
    public static IDisposable CreateSpan()
    {
        var previousSpanId = SpanId;
        var previousParentSpanId = ParentSpanId;

        ParentSpanId = SpanId;
        SpanId = GenerateSpanId();

        return new SpanScope(previousSpanId, previousParentSpanId);
    }

    /// <summary>
    /// Ensures a correlation ID exists in the context.
    /// If one doesn't exist, generates a new one.
    /// </summary>
    /// <returns>The current or newly generated correlation ID.</returns>
    public static string EnsureCorrelationId()
    {
        if (string.IsNullOrEmpty(CorrelationId))
        {
            CorrelationId = GenerateCorrelationId();
        }
        return CorrelationId;
    }

    /// <summary>
    /// Ensures a span ID exists in the context.
    /// If one doesn't exist, generates a new one.
    /// </summary>
    /// <returns>The current or newly generated span ID.</returns>
    public static string EnsureSpanId()
    {
        if (string.IsNullOrEmpty(SpanId))
        {
            SpanId = GenerateSpanId();
        }
        return SpanId;
    }

    private sealed class SpanScope : IDisposable
    {
        private readonly string? _previousSpanId;
        private readonly string? _previousParentSpanId;

        public SpanScope(string? previousSpanId, string? previousParentSpanId)
        {
            _previousSpanId = previousSpanId;
            _previousParentSpanId = previousParentSpanId;
        }

        public void Dispose()
        {
            SpanId = _previousSpanId;
            ParentSpanId = _previousParentSpanId;
        }
    }
}