using Payment.Application.Interfaces;
using Payment.Domain.Interfaces;
using Payment.Contract.Common;

namespace Payment.Infrastructure.Routing;

public class PaymentRouter : IPaymentRouter
{
    private readonly IEnumerable<IRoutingStrategy> _strategies;
    private readonly IConnectorMetricsService _connectorMetricsService;

    public PaymentRouter(IEnumerable<IRoutingStrategy> strategies, IConnectorMetricsService connectorMetricsService)
    {
        _strategies = strategies;
        _connectorMetricsService = connectorMetricsService;
    }

    public async Task<Result<IEnumerable<string>>> GetRoutesAsync(string binNumber, decimal amount, string currency, string? merchantId = null, CancellationToken cancellationToken = default)
    {
        var sortedStrategies = _strategies.OrderByDescending(s => s.Priority);

        foreach (var strategy in sortedStrategies)
        {
            if (await strategy.CanHandleAsync(binNumber, amount, currency, merchantId, cancellationToken))
            {
                var result = await strategy.ExecuteAsync(binNumber, amount, currency, merchantId, cancellationToken);
                if (result.IsSuccess && result.Value.Any())
                {
                    // Filter based on health (Circuit Breaker status)
                    var candidates = result.Value.ToList();
                    var healthyCandidates = new List<string>();

                    foreach (var connector in candidates)
                    {
                        var summary = _connectorMetricsService.GetSummary(connector);
                        
                        // If Circuit Breaker is OPEN, the connector is unhealthy/dead.
                        if (summary.State != "Open")
                        {
                            healthyCandidates.Add(connector);
                        }
                    }
                    
                    if (healthyCandidates.Any())
                    {
                        return Result<IEnumerable<string>>.Success(healthyCandidates);
                    }
                    
                    return Result<IEnumerable<string>>.Failure("All suitable connectors are currently unavailable (Circuit Open).", "Routing.AllUnhealthy", "ServiceUnavailable");
                }
            }
        }

        return Result<IEnumerable<string>>.Failure("No suitable route found.", "Routing.NoRoute", "NotFound");
    }
}
