using Payment.Domain.Common;

namespace Payment.Domain.Entities;

public class WebhookOutboxMessage
{
    public Guid Id { get; set; }
    public DateTime OccurredOn { get; set; }
    public string EventType { get; set; } = string.Empty;
    public string Payload { get; set; } = string.Empty;
    public string MerchantId { get; set; } = string.Empty;
    public WebhookStatus Status { get; set; }
    public int RetryCount { get; set; }
    public DateTime? LastAttempt { get; set; }
}

public enum WebhookStatus
{
    Pending = 0,
    Published = 1,
    Failed = 2
}
