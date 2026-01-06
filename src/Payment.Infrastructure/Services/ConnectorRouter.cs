using Microsoft.Extensions.DependencyInjection;
using Payment.Application.Interfaces;
using Payment.Domain.Entities;
using Payment.Domain.Interfaces;
using Payment.Infrastructure.Connectors.Nestpay;


namespace Payment.Infrastructure.Services;

public class ConnectorRouter : IConnectorRouter
{
    private readonly IServiceProvider _serviceProvider;
    private readonly IMetricsCollector _metricsCollector;

    public ConnectorRouter(IServiceProvider serviceProvider, IMetricsCollector metricsCollector)
    {
        _serviceProvider = serviceProvider;
        _metricsCollector = metricsCollector;
    }

    public IPaymentConnector GetConnector(ConnectorConfiguration config)
    {
        // All connectors currently use NestpayConnector implementation
        // Bank differentiation is done via ConnectorConfiguration credentials
        IPaymentConnector connector = _serviceProvider.GetRequiredService<NestpayConnector>();

        var loggingDecorator = new Connectors.Decorators.LoggingConnectorDecorator(connector, _serviceProvider);
        return new Connectors.Decorators.MetricCollectingConnectorDecorator(loggingDecorator, _metricsCollector);
    }


    public IVoidConnector? GetVoidConnector(ConnectorConfiguration config)
    {
        // For now, return null as connector implementations need to implement IVoidConnector
        // TODO: Implement IVoidConnector for each bank connector
        return null;
    }

    public IRefundConnector? GetRefundConnector(ConnectorConfiguration config)
    {
        // For now, return null as connector implementations need to implement IRefundConnector
        // TODO: Implement IRefundConnector for each bank connector
        return null;
    }

    public IPreAuthConnector GetPreAuthConnector(ConnectorConfiguration config)
    {
        var paymentConnector = GetConnector(config);
        
        if (paymentConnector is not IPreAuthConnector preAuthConnector)
        {
            throw new InvalidOperationException(
                $"Connector {config.Connector?.Type.ToString() ?? "Unknown"} does not support Pre-Auth operations");
        }
        
        return preAuthConnector;
    }
}
