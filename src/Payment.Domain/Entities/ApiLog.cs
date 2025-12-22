using Payment.Domain.Common;
using Payment.Domain.Enums;

namespace Payment.Domain.Entities;

/// <summary>
/// Technical API call logs for debugging and compliance.
/// Logs both inbound (merchant to us) and outbound (us to bank) calls.
/// Sensitive data must be masked before storage.
/// </summary>
public class ApiLog : BaseEntity
{
    /// <summary>Transaction this log belongs to (nullable for non-transaction calls)</summary>
    public Guid? TransactionId { get; private set; }
    
    /// <summary>Correlation ID for tracing related calls</summary>
    public string? CorrelationId { get; private set; }
    
    /// <summary>Direction of the API call</summary>
    public ApiDirection Direction { get; private set; }
    
    /// <summary>Provider/connector code (e.g., "HALKBANK", "ISBANK")</summary>
    public string? ProviderCode { get; private set; }
    
    /// <summary>Full URL of the API call</summary>
    public string Url { get; private set; } = string.Empty;
    
    /// <summary>HTTP method used</summary>
    public ApiHttpMethod Method { get; private set; }
    
    /// <summary>Request body (sensitive data should be masked)</summary>
    public string? RequestBody { get; private set; }
    
    /// <summary>Response body (sensitive data should be masked)</summary>
    public string? ResponseBody { get; private set; }
    
    /// <summary>HTTP status code of the response</summary>
    public short? HttpStatusCode { get; private set; }
    
    /// <summary>Response latency in milliseconds</summary>
    public int? LatencyMs { get; private set; }
    
    // Navigation
    public Transaction? Transaction { get; private set; }
    
    private ApiLog() { } // For EF Core
    
    public ApiLog(
        ApiDirection direction,
        string url,
        ApiHttpMethod method,
        Guid? transactionId = null,
        string? correlationId = null,
        string? providerCode = null)
    {
        Direction = direction;
        Url = url;
        Method = method;
        TransactionId = transactionId;
        CorrelationId = correlationId;
        ProviderCode = providerCode;
    }
    
    /// <summary>Sets the request body (should be masked for sensitive data)</summary>
    public void SetRequestBody(string requestBody)
    {
        RequestBody = requestBody;
    }
    
    /// <summary>Sets the response data</summary>
    public void SetResponse(string? responseBody, short httpStatusCode, int latencyMs)
    {
        ResponseBody = responseBody;
        HttpStatusCode = httpStatusCode;
        LatencyMs = latencyMs;
    }
}
