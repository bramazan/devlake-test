using Payment.Domain.Common;

namespace Payment.Domain.Entities;

public class DeadLetterMessage : BaseEntity, IAggregateRoot
{
    public string QueueName { get; private set; }
    public string MessageType { get; private set; }
    public string MessageBody { get; private set; }
    public string ErrorMessage { get; private set; }
    public string? StackTrace { get; private set; }
    public int RetryCount { get; private set; }
    public DateTime FailedAt { get; private set; }
    public DateTime? RetriedAt { get; private set; }
    public string? RetriedBy { get; private set; }
    public DlqStatus Status { get; private set; }

    // EF Core constructor
    private DeadLetterMessage() { }

    public DeadLetterMessage(
        string queueName,
        string messageType,
        string messageBody,
        string errorMessage,
        string? stackTrace = null,
        int retryCount = 0)
    {
        QueueName = queueName ?? throw new ArgumentNullException(nameof(queueName));
        MessageType = messageType ?? throw new ArgumentNullException(nameof(messageType));
        MessageBody = messageBody ?? throw new ArgumentNullException(nameof(messageBody));
        ErrorMessage = errorMessage ?? throw new ArgumentNullException(nameof(errorMessage));
        StackTrace = stackTrace;
        RetryCount = retryCount;
        FailedAt = DateTime.UtcNow;
        Status = DlqStatus.Pending;
    }

    public void MarkAsRetried(string retriedBy)
    {
        if (string.IsNullOrWhiteSpace(retriedBy))
            throw new ArgumentException("RetriedBy cannot be null or empty", nameof(retriedBy));

        Status = DlqStatus.Retried;
        RetriedAt = DateTime.UtcNow;
        RetriedBy = retriedBy;
        RetryCount++;
        UpdatedAt = DateTime.UtcNow;
    }

    public void MarkAsResolved()
    {
        Status = DlqStatus.Resolved;
        UpdatedAt = DateTime.UtcNow;
    }

    public void MarkAsDeleted()
    {
        Status = DlqStatus.Deleted;
        UpdatedAt = DateTime.UtcNow;
    }
}

public enum DlqStatus
{
    Pending = 0,
    Retried = 1,
    Resolved = 2,
    Deleted = 3
}
