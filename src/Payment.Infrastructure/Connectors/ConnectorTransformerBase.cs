using Payment.Domain.Entities;
using Payment.Domain.Interfaces;
using Payment.Domain.Models;

namespace Payment.Infrastructure.Connectors;

public abstract class ConnectorTransformerBase<TConnectorRequest, TConnectorResponse> : IConnectorTransformer<TConnectorRequest, TConnectorResponse>
{
    public abstract TConnectorRequest TransformRequest(PaymentRequest request, ConnectorConfiguration config);

    public abstract PaymentResponse TransformResponse(TConnectorResponse response, PaymentRequest originalRequest);

    public abstract PaymentError MapError(string connectorCode, string connectorMessage);
}
