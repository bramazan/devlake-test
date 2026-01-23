using Payment.Domain.Entities;
using Payment.Domain.Interfaces;

namespace Payment.Application.Interfaces;

public interface IConnectorRouter
{
    /// <summary>
    /// Gets the connector for the specified configuration.
    /// The returned connector implements all supported interfaces (IPaymentGateway, IVoidGateway, IPreAuthGateway).
    /// </summary>
    IPaymentGateway GetConnector(ConnectorConfiguration config);
}
