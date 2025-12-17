using Payment.Domain.Entities;
using Payment.Domain.Interfaces;

namespace Payment.Application.Interfaces;

public interface IConnectorRouter
{
    IPaymentConnector GetConnector(ConnectorConfiguration config);
    IVoidConnector? GetVoidConnector(ConnectorConfiguration config);
    IRefundConnector? GetRefundConnector(ConnectorConfiguration config);
    IPreAuthConnector GetPreAuthConnector(ConnectorConfiguration config);
}
