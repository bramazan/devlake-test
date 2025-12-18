using System.Collections.Generic;
using System.Threading.Tasks;

namespace Payment.Domain.Interfaces;

public record ConnectorHealth(double SuccessRate, long TotalTransactions);

public interface IMetricsCollector
{
    Task RecordTransactionAsync(string connectorCode, bool isSuccess, long durationMs);
    Task<ConnectorHealth> GetHealthAsync(string connectorCode);
    Task<Dictionary<string, long>> GetLatencyDistributionAsync(string connectorCode);
}
