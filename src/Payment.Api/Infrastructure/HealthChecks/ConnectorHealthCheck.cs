using Microsoft.Extensions.Diagnostics.HealthChecks;
using Payment.Application.Interfaces;

namespace Payment.Api.Infrastructure.HealthChecks;

public class ConnectorHealthCheck : IHealthCheck
{
    private readonly IConnectorMetricsService _metrics;

    public ConnectorHealthCheck(IConnectorMetricsService metrics)
    {
        _metrics = metrics;
    }

    public Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context, 
        CancellationToken cancellationToken = default)
    {
        var summaries = _metrics.GetAllSummaries().ToList();
        var unhealthyConnectors = summaries.Where(s => s.State == "Open").ToList();
        var degradedConnectors = summaries.Where(s => s.State == "HalfOpen").ToList();
        
        var data = summaries.ToDictionary(
            s => s.BankCode, 
            s => (object)new 
            { 
                s.State, 
                Latency = s.AverageLatencyMs, 
                s.SuccessCount, 
                s.FailureCount,
                LastChange = s.LastStateChange
            }
        );

        if (unhealthyConnectors.Any())
        {
            return Task.FromResult(
                HealthCheckResult.Degraded(
                    $"Connectors down: {string.Join(", ", unhealthyConnectors.Select(c => c.BankCode))}", 
                    exception: null,
                    data: data));
        }

        if (degradedConnectors.Any())
        {
             return Task.FromResult(
                HealthCheckResult.Degraded(
                    $"Connectors recovering: {string.Join(", ", degradedConnectors.Select(c => c.BankCode))}", 
                    exception: null,
                    data: data));
        }

        return Task.FromResult(
            HealthCheckResult.Healthy("All connectors are operating normally.", 
            data: data));
    }
}
