namespace Payment.Application.Models;

public class ConnectorHealthSummary
{
    public string BankCode { get; set; } = string.Empty;
    public string State { get; set; } = "Closed"; // Closed, Open, HalfOpen
    public DateTime LastStateChange { get; set; } = DateTime.UtcNow;
    
    // Simple cumulative counters for MVP
    public long SuccessCount { get; set; }
    public long FailureCount { get; set; }
    public double AverageLatencyMs { get; set; }
}
