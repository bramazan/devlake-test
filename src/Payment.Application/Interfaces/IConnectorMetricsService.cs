namespace Payment.Application.Interfaces;

using System.Collections.Generic;
using Payment.Application.Models;

public interface IConnectorMetricsService
{
    void UpdateCircuitState(string bankCode, string state);
    void RecordTransaction(string bankCode, bool isSuccess, double latencyMs);
    ConnectorHealthSummary GetSummary(string bankCode);
    IEnumerable<ConnectorHealthSummary> GetAllSummaries();
}
