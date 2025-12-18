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

    public async Task<Result<IEnumerable<string>>> GetRoutesAsync(string binNumber, decimal amount, string? merchantId = null, CancellationToken cancellationToken = default)
    {
        var sortedStrategies = _strategies.OrderByDescending(s => s.Priority);

        foreach (var strategy in sortedStrategies)
        {
            if (await strategy.CanHandleAsync(binNumber, amount, merchantId, cancellationToken))
            {
                var result = await strategy.ExecuteAsync(binNumber, amount, merchantId, cancellationToken);
                if (result.IsSuccess && result.Value.Any())
                {
                    // Filter based on health (Circuit Breaker status)
                    var candidates = result.Value.ToList();
                    var healthyCandidates = new List<string>();
                    var unhealthyCandidates = new List<string>();

                    foreach (var connector in candidates)
                    {
                        var summary = _connectorMetricsService.GetSummary(connector);
                        
                        // If Circuit Breaker is OPEN, the connector is unhealthy/dead.
                        if (summary.State == "Open")
                        {
                            unhealthyCandidates.Add(connector);
                        }
                        else
                        {
                            healthyCandidates.Add(connector);
                        }
                    }

                    // Priority: Healthy Connectors.
                    // If no healthy connectors exist, we fail (Fail Fast) or return unhealthy ones if desired?
                    // Technical Design says: "Filter: If State == Open, exclude... Fallback: If all are Open, return Failure"
                    
                    if (healthyCandidates.Any())
                    {
                        return Result<IEnumerable<string>>.Success(healthyCandidates);
                    }
                    
                    // All candidates are unhealthy (Open Metrics)
                    // We return failure so the caller knows no route is available.
                    return Result<IEnumerable<string>>.Failure("All suitable connectors are currently unavailable (Circuit Open).", "Routing.AllUnhealthy", "ServiceUnavailable");
                }
            }
        }

        return Result<IEnumerable<string>>.Failure("No suitable route found.", "Routing.NoRoute", "NotFound");
    }
}
