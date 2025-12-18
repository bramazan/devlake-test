using System.Collections.Concurrent;
using Payment.Application.Interfaces;
using Payment.Application.Models;

namespace Payment.Infrastructure.Services.Monitoring;

public class ConnectorMetricsService : IConnectorMetricsService
{
    private readonly ConcurrentDictionary<string, ConnectorMetricContainer> _metrics = new();
    private readonly Payment.Domain.Interfaces.IMetricsCollector _redisCollector;

    public ConnectorMetricsService(Payment.Domain.Interfaces.IMetricsCollector redisCollector)
    {
        _redisCollector = redisCollector;
    }

    public void UpdateCircuitState(string bankCode, string state)
    {
        var container = _metrics.GetOrAdd(bankCode, _ => new ConnectorMetricContainer(bankCode));
        container.UpdateState(state);
    }

    public void RecordTransaction(string bankCode, bool isSuccess, double latencyMs)
    {
        var container = _metrics.GetOrAdd(bankCode, _ => new ConnectorMetricContainer(bankCode));
        container.RecordTransaction(isSuccess, latencyMs);
        
        // Fire and forget to Redis
        _ = _redisCollector.RecordTransactionAsync(bankCode, isSuccess, (long)latencyMs);
    }

    public ConnectorHealthSummary GetSummary(string bankCode)
    {
        if (_metrics.TryGetValue(bankCode, out var container))
        {
            return container.ToSummary();
        }
        return new ConnectorHealthSummary { BankCode = bankCode, State = "Unknown" };
    }

    public IEnumerable<ConnectorHealthSummary> GetAllSummaries()
    {
        return _metrics.Values.Select(c => c.ToSummary());
    }

    private class ConnectorMetricContainer
    {
        private readonly string _bankCode;
        private volatile string _state = "Closed";
        private DateTime _lastStateChange = DateTime.UtcNow;
        
        private long _successCount;
        private long _failureCount;
        private long _totalLatencyMs;

        public ConnectorMetricContainer(string bankCode)
        {
            _bankCode = bankCode;
        }

        public void UpdateState(string newState)
        {
            if (_state != newState)
            {
                _state = newState;
                _lastStateChange = DateTime.UtcNow;
            }
        }

        public void RecordTransaction(bool isSuccess, double latencyMs)
        {
            if (isSuccess)
            {
                Interlocked.Increment(ref _successCount);
                Interlocked.Add(ref _totalLatencyMs, (long)latencyMs);
            }
            else
            {
                Interlocked.Increment(ref _failureCount);
            }
        }

        public ConnectorHealthSummary ToSummary()
        {
            long success = Interlocked.Read(ref _successCount);
            long failure = Interlocked.Read(ref _failureCount);
            long totalLatency = Interlocked.Read(ref _totalLatencyMs);
            double avgLatency = success > 0 ? (double)totalLatency / success : 0;

            return new ConnectorHealthSummary
            {
                BankCode = _bankCode,
                State = _state,
                LastStateChange = _lastStateChange,
                SuccessCount = success,
                FailureCount = failure,
                AverageLatencyMs = avgLatency
            };
        }
    }
}
