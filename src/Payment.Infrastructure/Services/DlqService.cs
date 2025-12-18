using MassTransit;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Payment.Application.Interfaces;
using Payment.Domain.Entities;
using Payment.Domain.Interfaces;

namespace Payment.Infrastructure.Services;

public class DlqService : IDlqService
{
    private readonly IRepository<DeadLetterMessage> _repository;
    private readonly IAppDbContext _dbContext;
    private readonly IPublishEndpoint _publishEndpoint;
    private readonly ILogger<DlqService> _logger;

    public DlqService(
        IRepository<DeadLetterMessage> repository,
        IAppDbContext dbContext,
        IPublishEndpoint publishEndpoint,
        ILogger<DlqService> logger)
    {
        _repository = repository;
        _dbContext = dbContext;
        _publishEndpoint = publishEndpoint;
        _logger = logger;
    }

    public async Task<(IEnumerable<DeadLetterMessage> Messages, int TotalCount, string? NextCursor)> GetMessagesAsync(
        string? queueName = null,
        DlqStatus? status = null,
        DateTime? fromDate = null,
        DateTime? toDate = null,
        int pageSize = 50,
        string? cursor = null,
        CancellationToken cancellationToken = default)
    {
        pageSize = Math.Min(pageSize, 100); // Max 100 items per page

        var query = _dbContext.DeadLetterMessages.AsQueryable();

        // Apply filters
        if (!string.IsNullOrWhiteSpace(queueName))
            query = query.Where(m => m.QueueName == queueName);

        if (status.HasValue)
            query = query.Where(m => m.Status == status.Value);

        if (fromDate.HasValue)
            query = query.Where(m => m.FailedAt >= fromDate.Value);

        if (toDate.HasValue)
            query = query.Where(m => m.FailedAt <= toDate.Value);

        // Get total count
        var totalCount = await query.CountAsync(cancellationToken);

        // Apply cursor-based pagination
        if (!string.IsNullOrWhiteSpace(cursor) && Guid.TryParse(cursor, out var cursorId))
        {
            var cursorMessage = await _dbContext.DeadLetterMessages
                .Where(m => m.Id == cursorId)
                .FirstOrDefaultAsync(cancellationToken);

            if (cursorMessage != null)
            {
                query = query.Where(m => m.FailedAt < cursorMessage.FailedAt ||
                                        (m.FailedAt == cursorMessage.FailedAt && m.Id.CompareTo(cursorId) < 0));
            }
        }

        // Order and take
        var messages = await query
            .OrderByDescending(m => m.FailedAt)
            .ThenByDescending(m => m.Id)
            .Take(pageSize + 1) // Take one extra to determine if there's a next page
            .ToListAsync(cancellationToken);

        // Determine next cursor
        string? nextCursor = null;
        if (messages.Count > pageSize)
        {
            nextCursor = messages[pageSize - 1].Id.ToString();
            messages = messages.Take(pageSize).ToList();
        }

        _logger.LogInformation(
            "Retrieved {Count} DLQ messages. QueueName: {QueueName}, Status: {Status}, TotalCount: {TotalCount}",
            messages.Count, queueName, status, totalCount);

        return (messages, totalCount, nextCursor);
    }

    public async Task<DeadLetterMessage> GetMessageByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var message = await _repository.GetByIdAsync(id, cancellationToken);
        if (message == null)
        {
            _logger.LogWarning("DLQ message not found: {MessageId}", id);
            throw new InvalidOperationException($"DLQ message not found: {id}");
        }

        return message;
    }

    public async Task RetryMessageAsync(
        Guid id,
        string retriedBy,
        CancellationToken cancellationToken = default)
    {
        var message = await GetMessageByIdAsync(id, cancellationToken);

        if (message.Status == DlqStatus.Retried)
        {
            _logger.LogWarning("Message already retried: {MessageId}", id);
            throw new InvalidOperationException($"Message already retried: {id}");
        }

        try
        {
            // Deserialize and republish the original message
            // Note: This is a simplified version. In production, you'd need to handle different message types
            var messageObject = System.Text.Json.JsonSerializer.Deserialize<object>(message.MessageBody);
            
            // Publish to the original queue
            await _publishEndpoint.Publish(messageObject, cancellationToken);

            // Update message status
            message.MarkAsRetried(retriedBy);
            _repository.Update(message);
            await _dbContext.SaveChangesAsync(cancellationToken);

            _logger.LogInformation(
                "Successfully retried DLQ message: {MessageId}, QueueName: {QueueName}, RetriedBy: {RetriedBy}",
                id, message.QueueName, retriedBy);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to retry DLQ message: {MessageId}", id);
            throw new InvalidOperationException($"Failed to retry message: {ex.Message}", ex);
        }
    }

    public async Task<(int RetriedCount, int FailedCount, List<(Guid MessageId, string Error)> Errors)> BulkRetryAsync(
        string? queueName = null,
        DlqStatus? status = null,
        int maxCount = 50,
        string retriedBy = "System",
        CancellationToken cancellationToken = default)
    {
        maxCount = Math.Min(maxCount, 100); // Max 100 messages per bulk operation

        var query = _dbContext.DeadLetterMessages.AsQueryable();

        if (!string.IsNullOrWhiteSpace(queueName))
            query = query.Where(m => m.QueueName == queueName);

        if (status.HasValue)
            query = query.Where(m => m.Status == status.Value);
        else
            query = query.Where(m => m.Status == DlqStatus.Pending); // Default to pending only

        var messages = await query
            .OrderBy(m => m.FailedAt)
            .Take(maxCount)
            .ToListAsync(cancellationToken);

        int retriedCount = 0;
        int failedCount = 0;
        var errors = new List<(Guid MessageId, string Error)>();

        foreach (var message in messages)
        {
            try
            {
                await RetryMessageAsync(message.Id, retriedBy, cancellationToken);
                retriedCount++;
            }
            catch (Exception ex)
            {
                failedCount++;
                errors.Add((message.Id, ex.Message));
                _logger.LogError(ex, "Bulk retry failed for message: {MessageId}", message.Id);
            }
        }

        _logger.LogInformation(
            "Bulk retry completed. Retried: {RetriedCount}, Failed: {FailedCount}, QueueName: {QueueName}",
            retriedCount, failedCount, queueName);

        return (retriedCount, failedCount, errors);
    }

    public async Task DeleteMessageAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var message = await GetMessageByIdAsync(id, cancellationToken);

        message.MarkAsDeleted();
        _repository.Update(message);
        await _dbContext.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("DLQ message marked as deleted: {MessageId}", id);
    }
}
