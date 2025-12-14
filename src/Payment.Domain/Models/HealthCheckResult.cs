using System;
using System.Collections.Generic;

namespace Payment.Domain.Models;

public class HealthCheckResult
{
    public bool IsHealthy { get; set; }
    public string ConnectorName { get; set; }
    public Guid ConnectorConfigId { get; set; }
    public string Message { get; set; }
    public int LatencyMs { get; set; }
    public DateTime CheckedAt { get; set; }
    public Dictionary<string, object> Metadata { get; set; }
}
