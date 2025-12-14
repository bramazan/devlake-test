using Payment.Domain.Entities;
using Payment.Domain.Models;

namespace Payment.Domain.Interfaces;

public interface IConnectorTransformer<TConnectorRequest, TConnectorResponse>
{
    TConnectorRequest TransformRequest(PaymentRequest request, ConnectorConfiguration config);
    PaymentResponse TransformResponse(TConnectorResponse response, PaymentRequest originalRequest);
    PaymentError MapError(string connectorCode, string connectorMessage);
}
