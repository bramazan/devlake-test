using Payment.Domain.Entities;

namespace Payment.Application.Interfaces;

public interface IDlqService
{
    Task<(IEnumerable<DeadLetterMessage> Messages, int TotalCount, string? NextCursor)> GetMessagesAsync(
        string? queueName = null,
        DlqStatus? status = null,
        DateTime? fromDate = null,
        DateTime? toDate = null,
        int pageSize = 50,
        string? cursor = null,
        CancellationToken cancellationToken = default);

    Task<DeadLetterMessage> GetMessageByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task RetryMessageAsync(
        Guid id,
        string retriedBy,
        CancellationToken cancellationToken = default);

    Task<(int RetriedCount, int FailedCount, List<(Guid MessageId, string Error)> Errors)> BulkRetryAsync(
        string? queueName = null,
        DlqStatus? status = null,
        int maxCount = 50,
        string retriedBy = "System",
        CancellationToken cancellationToken = default);

    Task DeleteMessageAsync(
        Guid id,
        CancellationToken cancellationToken = default);
}
