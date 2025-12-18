using Polly;
using Polly.Extensions.Http;
using Payment.Application.Interfaces;

namespace Payment.Infrastructure.Resilience;

public static class ConnectorPolicyBuilder
{
    public static IAsyncPolicy<HttpResponseMessage> CreateCircuitBreakerPolicy(
        string bankCode, 
        IConnectorMetricsService metrics)
    {
        return HttpPolicyExtensions
            .HandleTransientHttpError()
            .CircuitBreakerAsync(
                handledEventsAllowedBeforeBreaking: 5,
                durationOfBreak: TimeSpan.FromSeconds(30),
                onBreak: (outcome, timespan) => metrics.UpdateCircuitState(bankCode, "Open"),
                onReset: () => metrics.UpdateCircuitState(bankCode, "Closed"),
                onHalfOpen: () => metrics.UpdateCircuitState(bankCode, "HalfOpen")
            );
    }

    public static IAsyncPolicy<HttpResponseMessage> CreateRetryPolicy(
        string bankCode,
        IConnectorMetricsService metrics)
    {
        return HttpPolicyExtensions
            .HandleTransientHttpError()
            .WaitAndRetryAsync(3, retryAttempt => TimeSpan.FromSeconds(Math.Pow(2, retryAttempt)),
                onRetry: (outcome, timespan, retryCount, context) => 
                {
                    // Optionally record retry logic here
                    // metrics.RecordRetry(bankCode); 
                });
    }
}
