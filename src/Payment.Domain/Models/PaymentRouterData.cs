using Payment.Domain.Entities;

namespace Payment.Domain.Models;

public class PaymentRouterData<TRequest, TResponse>
{
    public string FlowId { get; init; } = string.Empty;
    public string MerchantId { get; init; } = string.Empty;
    public string ConnectorId { get; init; } = string.Empty;
    public TRequest Request { get; init; } = default!;
    public TResponse? Response { get; set; }
    public ConnectorConfiguration ConnectorConfig { get; init; } = null!;
    public ConnectorAuthType AuthType { get; init; } = new ConnectorAuthType.NoAuth();
    public AddressInfo? BillingAddress { get; init; }
    public AddressInfo? ShippingAddress { get; init; }
    public Dictionary<string, object> ConnectorMetadata { get; init; } = new();
    public DateTime StartTime { get; init; }
    public long DurationMs { get; set; }

    public static PaymentRouterData<TRequest, TResponse> Create(
        string flowId,
        string merchantId,
        ConnectorConfiguration config,
        TRequest request,
        ConnectorAuthType authType,
        AddressInfo? billingAddress = null,
        AddressInfo? shippingAddress = null)
    {
        return new PaymentRouterData<TRequest, TResponse>
        {
            FlowId = flowId,
            MerchantId = merchantId,
            ConnectorId = config.ConnectorId.ToString(),
            ConnectorConfig = config,
            Request = request,
            AuthType = authType,
            BillingAddress = billingAddress,
            ShippingAddress = shippingAddress,
            StartTime = DateTime.UtcNow
        };
    }
}
