namespace Payment.Infrastructure.Services.Monitoring;

public class SlaOptions
{
    public const string SectionName = "Sla";

    public double MaxErrorRateThreshold { get; set; } = 0.05; // 5%
    public double MaxLatencyP99ThresholdMs { get; set; } = 3000;
    public int WindowSizeMinutes { get; set; } = 5;
}
