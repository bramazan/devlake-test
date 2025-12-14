using Microsoft.Extensions.DependencyInjection;
using Payment.Application.Interfaces;
using Payment.Domain.Entities;
using Payment.Domain.Interfaces;
using Payment.Infrastructure.Connectors;
using Payment.Infrastructure.Connectors.Nestpay;

namespace Payment.Infrastructure.Services;

public class ConnectorRouter : IConnectorRouter
{
    private readonly IServiceProvider _serviceProvider;

    public ConnectorRouter(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public IPaymentConnector GetConnector(ConnectorConfiguration config)
    {
        if (config.Connector == null)
        {
            // Fallback if Connector entity is not loaded, though it should be.
            // In a real scenario, we might throw or try to load it.
            // For now, assuming it's loaded or we can infer from other properties if needed.
            return _serviceProvider.GetRequiredService<SimulatedPaymentConnector>();
        }

        return config.Connector.Type switch
        {
            Domain.Enums.ConnectorType.Nestpay or
            Domain.Enums.ConnectorType.AkbankNestpay or
            Domain.Enums.ConnectorType.HalkbankNestpay or
            Domain.Enums.ConnectorType.TFKBNestpay or
            Domain.Enums.ConnectorType.AnadoluNestpay => _serviceProvider.GetRequiredService<NestpayConnector>(),
            
            _ => _serviceProvider.GetRequiredService<SimulatedPaymentConnector>()
        };
    }
}
