using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization;
using Serilog.Events;
using Serilog.Formatting;

namespace Payment.Infrastructure.Logging;

/// <summary>
/// ECS (Elastic Common Schema) uyumlu structured log formatter.
/// Produces JSON output compatible with Elasticsearch and other log aggregation systems.
/// </summary>
public class StructuredLogFormatter : ITextFormatter
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = false,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
    };

    private readonly string _serviceName;
    private readonly string? _serviceVersion;
    private readonly string? _environment;
    private readonly string _nodeName;

    /// <summary>
    /// Creates a new instance of StructuredLogFormatter with default service info from assembly.
    /// </summary>
    public StructuredLogFormatter() : this(null, null, null, null)
    {
    }

    /// <summary>
    /// Creates a new instance of StructuredLogFormatter with custom service info.
    /// </summary>
    /// <param name="serviceName">The name of the service.</param>
    /// <param name="serviceVersion">The version of the service.</param>
    /// <param name="environment">The environment name (e.g., production, development).</param>
    /// <param name="nodeName">The node/pod name.</param>
    public StructuredLogFormatter(
        string? serviceName = null,
        string? serviceVersion = null,
        string? environment = null,
        string? nodeName = null)
    {
        _serviceName = serviceName ?? GetDefaultServiceName();
        _serviceVersion = serviceVersion ?? GetDefaultServiceVersion();
        _environment = environment ?? Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Unknown";
        _nodeName = nodeName ?? Environment.MachineName;
    }

    /// <summary>
    /// Formats a log event to ECS-compatible JSON.
    /// </summary>
    public void Format(LogEvent logEvent, TextWriter output)
    {
        var ecsLog = new EcsLogEntry
        {
            Timestamp = logEvent.Timestamp.UtcDateTime.ToString("yyyy-MM-ddTHH:mm:ss.fffZ"),
            LogLevel = ConvertLogLevel(logEvent.Level),
            Message = logEvent.RenderMessage(),
            Service = new ServiceInfo
            {
                Name = _serviceName,
                Version = _serviceVersion,
                Environment = _environment,
                Node = _nodeName
            },
            Trace = ExtractTraceInfo(logEvent),
            Code = ExtractCodeInfo(logEvent),
            Error = ExtractErrorInfo(logEvent),
            Payload = ExtractPayload(logEvent)
        };

        var json = JsonSerializer.Serialize(ecsLog, JsonOptions);
        output.WriteLine(json);
    }

    private static string ConvertLogLevel(LogEventLevel level) => level switch
    {
        LogEventLevel.Verbose => "TRACE",
        LogEventLevel.Debug => "DEBUG",
        LogEventLevel.Information => "INFO",
        LogEventLevel.Warning => "WARN",
        LogEventLevel.Error => "ERROR",
        LogEventLevel.Fatal => "FATAL",
        _ => "UNKNOWN"
    };

    private TraceInfo? ExtractTraceInfo(LogEvent logEvent)
    {
        string? traceId = null;
        string? spanId = null;

        // First try to get from log properties
        if (logEvent.Properties.TryGetValue("CorrelationId", out var correlationIdProp))
        {
            traceId = GetScalarValue(correlationIdProp);
        }
        else if (logEvent.Properties.TryGetValue("TraceId", out var traceIdProp))
        {
            traceId = GetScalarValue(traceIdProp);
        }

        if (logEvent.Properties.TryGetValue("SpanId", out var spanIdProp))
        {
            spanId = GetScalarValue(spanIdProp);
        }

        // Fallback to context if not in properties
        if (string.IsNullOrEmpty(traceId))
        {
            traceId = CorrelationIdContext.CorrelationId;
        }

        if (string.IsNullOrEmpty(spanId))
        {
            spanId = CorrelationIdContext.SpanId;
        }

        if (string.IsNullOrEmpty(traceId) && string.IsNullOrEmpty(spanId))
        {
            return null;
        }

        return new TraceInfo
        {
            Id = traceId,
            SpanId = spanId
        };
    }

    private CodeInfo? ExtractCodeInfo(LogEvent logEvent)
    {
        string? sourceContext = null;
        string? memberName = null;
        int? lineNumber = null;

        if (logEvent.Properties.TryGetValue("SourceContext", out var sourceContextProp))
        {
            sourceContext = GetScalarValue(sourceContextProp);
        }

        if (logEvent.Properties.TryGetValue("MemberName", out var memberNameProp))
        {
            memberName = GetScalarValue(memberNameProp);
        }

        if (logEvent.Properties.TryGetValue("LineNumber", out var lineNumberProp))
        {
            if (int.TryParse(GetScalarValue(lineNumberProp), out var line))
            {
                lineNumber = line;
            }
        }

        if (string.IsNullOrEmpty(sourceContext) && string.IsNullOrEmpty(memberName))
        {
            return null;
        }

        return new CodeInfo
        {
            Namespace = sourceContext,
            Function = memberName,
            Line = lineNumber
        };
    }

    private ErrorInfo? ExtractErrorInfo(LogEvent logEvent)
    {
        if (logEvent.Exception == null)
        {
            return null;
        }

        return new ErrorInfo
        {
            Type = logEvent.Exception.GetType().FullName ?? logEvent.Exception.GetType().Name,
            Message = logEvent.Exception.Message,
            StackTrace = logEvent.Exception.StackTrace
        };
    }

    private Dictionary<string, object>? ExtractPayload(LogEvent logEvent)
    {
        var payload = new Dictionary<string, object>();

        // Define standard properties to exclude from payload
        var standardProperties = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "SourceContext",
            "CorrelationId",
            "TraceId",
            "SpanId",
            "MemberName",
            "LineNumber",
            "MachineName",
            "ThreadId",
            "ThreadName",
            "ProcessId",
            "ProcessName",
            "EnvironmentName",
            "Application"
        };

        foreach (var property in logEvent.Properties)
        {
            if (standardProperties.Contains(property.Key))
            {
                continue;
            }

            var value = ConvertPropertyValue(property.Value);
            if (value != null)
            {
                payload[property.Key] = value;
            }
        }

        return payload.Count > 0 ? payload : null;
    }

    private static object? ConvertPropertyValue(LogEventPropertyValue propertyValue)
    {
        return propertyValue switch
        {
            ScalarValue scalarValue => scalarValue.Value,
            SequenceValue sequenceValue => sequenceValue.Elements.Select(ConvertPropertyValue).ToList(),
            StructureValue structureValue => structureValue.Properties
                .ToDictionary(p => p.Name, p => ConvertPropertyValue(p.Value)),
            DictionaryValue dictionaryValue => dictionaryValue.Elements
                .ToDictionary(
                    kvp => kvp.Key.Value?.ToString() ?? string.Empty,
                    kvp => ConvertPropertyValue(kvp.Value)),
            _ => propertyValue.ToString()
        };
    }

    private static string? GetScalarValue(LogEventPropertyValue? propertyValue)
    {
        if (propertyValue is ScalarValue scalarValue)
        {
            return scalarValue.Value?.ToString();
        }
        return propertyValue?.ToString()?.Trim('"');
    }

    private static string GetDefaultServiceName()
    {
        return Assembly.GetEntryAssembly()?.GetName().Name ?? "payment-api";
    }

    private static string? GetDefaultServiceVersion()
    {
        return Assembly.GetEntryAssembly()?.GetName().Version?.ToString();
    }

    #region ECS Log Entry Models

    private sealed class EcsLogEntry
    {
        [JsonPropertyName("@timestamp")]
        public string Timestamp { get; init; } = default!;

        [JsonPropertyName("log.level")]
        public string LogLevel { get; init; } = default!;

        [JsonPropertyName("message")]
        public string Message { get; init; } = default!;

        [JsonPropertyName("service")]
        public ServiceInfo Service { get; init; } = default!;

        [JsonPropertyName("trace")]
        public TraceInfo? Trace { get; init; }

        [JsonPropertyName("code")]
        public CodeInfo? Code { get; init; }

        [JsonPropertyName("error")]
        public ErrorInfo? Error { get; init; }

        [JsonPropertyName("payload")]
        public Dictionary<string, object>? Payload { get; init; }
    }

    private sealed class ServiceInfo
    {
        [JsonPropertyName("name")]
        public string Name { get; init; } = default!;

        [JsonPropertyName("version")]
        public string? Version { get; init; }

        [JsonPropertyName("environment")]
        public string? Environment { get; init; }

        [JsonPropertyName("node")]
        public string? Node { get; init; }
    }

    private sealed class TraceInfo
    {
        [JsonPropertyName("id")]
        public string? Id { get; init; }

        [JsonPropertyName("span_id")]
        public string? SpanId { get; init; }
    }

    private sealed class CodeInfo
    {
        [JsonPropertyName("namespace")]
        public string? Namespace { get; init; }

        [JsonPropertyName("function")]
        public string? Function { get; init; }

        [JsonPropertyName("line")]
        public int? Line { get; init; }
    }

    private sealed class ErrorInfo
    {
        [JsonPropertyName("type")]
        public string? Type { get; init; }

        [JsonPropertyName("message")]
        public string? Message { get; init; }

        [JsonPropertyName("stack_trace")]
        public string? StackTrace { get; init; }
    }

    #endregion
}