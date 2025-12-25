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
    private readonly IMetricsCollector _metricsCollector;

    public ConnectorRouter(IServiceProvider serviceProvider, IMetricsCollector metricsCollector)
    {
        _serviceProvider = serviceProvider;
        _metricsCollector = metricsCollector;
    }

    public IPaymentConnector GetConnector(ConnectorConfiguration config)
    {
        if (config.Connector == null)
        {
            // Fallback
            var conn = _serviceProvider.GetRequiredService<SimulatedPaymentConnector>();
            var loggingConn = new Connectors.Decorators.LoggingConnectorDecorator(conn, _serviceProvider);
            return new Connectors.Decorators.MetricCollectingConnectorDecorator(loggingConn, _metricsCollector);
        }

        IPaymentConnector connector = config.Connector.Type switch
        {
            Domain.Enums.ConnectorType.Nestpay or
            Domain.Enums.ConnectorType.AkbankNestpay or
            Domain.Enums.ConnectorType.HalkbankNestpay or
            Domain.Enums.ConnectorType.TFKBNestpay or
            Domain.Enums.ConnectorType.AnadoluNestpay => _serviceProvider.GetRequiredService<NestpayConnector>(),
            
            Domain.Enums.ConnectorType.Halkbank => _serviceProvider.GetRequiredService<Payment.Infrastructure.Connectors.Halkbank.HalkbankConnector>(),
            
            Domain.Enums.ConnectorType.IsBankVPOS => _serviceProvider.GetRequiredService<Payment.Infrastructure.Connectors.IsBank.IsBankConnector>(),

            Domain.Enums.ConnectorType.Anadolubank => _serviceProvider.GetRequiredService<Payment.Infrastructure.Connectors.Anadolubank.AnadolubankConnector>(),

            Domain.Enums.ConnectorType.Akbank => _serviceProvider.GetRequiredService<Payment.Infrastructure.Connectors.Akbank.AkbankConnector>(),

            Domain.Enums.ConnectorType.Vakifbank => _serviceProvider.GetRequiredService<Payment.Infrastructure.Connectors.Vakifbank.VakifbankConnector>(),

            _ => _serviceProvider.GetRequiredService<SimulatedPaymentConnector>()
        };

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
