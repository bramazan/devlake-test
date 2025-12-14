namespace Payment.Infrastructure.Connectors.Nestpay;

public class NestpayConnectorConfig
{
    public string Name { get; set; }
    public string Password { get; set; }
    public string ClientId { get; set; }
    public string EndpointUrl { get; set; }
    public string ThreeDEndpointUrl { get; set; }
}
