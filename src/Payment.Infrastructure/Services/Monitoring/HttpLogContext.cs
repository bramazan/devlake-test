using System.Net.Http;

namespace Payment.Infrastructure.Services.Monitoring;

public static class HttpLogContext 
{
#if NET6_0_OR_GREATER
    public static readonly HttpRequestOptionsKey<Guid> TransactionIdKey = new("TransactionId");
#endif
    public const string TransactionId = "TransactionId"; 
}
