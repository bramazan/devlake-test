using Payment.Application.Interfaces;
using Payment.Domain.Interfaces;
using Payment.Contract.Common;

namespace Payment.Infrastructure.Routing;

public class PaymentRouter : IPaymentRouter
{
    private readonly IEnumerable<IRoutingStrategy> _strategies;
    private readonly IMetricsCollector _metricsCollector;

    public PaymentRouter(IEnumerable<IRoutingStrategy> strategies, IMetricsCollector metricsCollector)
    {
        _strategies = strategies;
        _metricsCollector = metricsCollector;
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
                    // Filter/Sort based on health
                    var candidates = result.Value.ToList();
                    var healthyCandidates = new List<string>();
                    var unhealthyCandidates = new List<string>();

                    foreach (var connector in candidates)
                    {
                        var health = await _metricsCollector.GetHealthAsync(connector);
                        // Threshold 80%? or configurable? Hardcoded for MVP as per design suggestion.
                        // Assuming GetHealthAsync returns a valid object even if no data (e.g. 100% success for unknown)
                        // My RedisMetricsCollector returns 1.0 if no data.
                        if (health.SuccessRate >= 0.8)
                        {
                            healthyCandidates.Add(connector);
                        }
                        else
                        {
                            unhealthyCandidates.Add(connector);
                        }
                    }

                    // If we have healthy candidates, use them.
                    // If all are unhealthy, fall back to unhealthy ones (don't block completely? or block?)
                    // Design said "Filter out". But if all are filtered -> outage?
                    // Safer to prioritize healthy, then unhealthy.
                    
                    var finalOrder = new List<string>();
                    finalOrder.AddRange(healthyCandidates);
                    // Append unhealthy at the end if you want to allow them as backup
                    // finalOrder.AddRange(unhealthyCandidates); 
                    
                    // IF purely "Smart Routing", we might want to skip unhealthy.
                    // But if it's the ONLY option (e.g. Strict Rule), skipping it means failure.
                    // Strategy Context matters.
                    // If Strategy is "Rules", we probably shouldn't filter strict rules?
                    // But if Strategy is "Cost", we definitely should filter.
                    
                    // Simple MVP: Return Healthy Only. If empty, return Unhealthy (fallback).
                    if (finalOrder.Any())
                    {
                        return Result<IEnumerable<string>>.Success(finalOrder);
                    }
                    else
                    {
                         // All unhealthy. Return original list? or Empty?
                         // Returning original list allows policies (Circuit Breaker) to handle it on execution.
                         return result;
                    }
                }
            }
        }

        return Result<IEnumerable<string>>.Failure("No suitable route found.", "Routing.NoRoute", "NotFound");
    }
}
