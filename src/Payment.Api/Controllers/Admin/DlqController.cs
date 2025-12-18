using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Payment.Application.Interfaces;
using Payment.Domain.Entities;

namespace Payment.Api.Controllers.Admin;

[ApiController]
[ApiVersion("1.0")]
[Route("v{version:apiVersion}/admin/dlq")]
[Authorize(Roles = "Admin")] // Requires admin role
public class DlqController : ControllerBase
{
    private readonly IDlqService _dlqService;
    private readonly ILogger<DlqController> _logger;

    public DlqController(IDlqService dlqService, ILogger<DlqController> logger)
    {
        _dlqService = dlqService;
        _logger = logger;
    }

    /// <summary>
    /// Get DLQ messages with filtering and pagination
    /// </summary>
    [HttpGet("messages")]
    [ProducesResponseType(typeof(DlqMessagesResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetMessages(
        [FromQuery] string? queueName = null,
        [FromQuery] DlqStatus? status = null,
        [FromQuery] DateTime? fromDate = null,
        [FromQuery] DateTime? toDate = null,
        [FromQuery] int pageSize = 50,
        [FromQuery] string? cursor = null,
        CancellationToken cancellationToken = default)
    {
        var (messages, totalCount, nextCursor) = await _dlqService.GetMessagesAsync(
            queueName, status, fromDate, toDate, pageSize, cursor, cancellationToken);

        var response = new DlqMessagesResponse
        {
            Messages = messages.Select(m => new DlqMessageDto
            {
                Id = m.Id,
                QueueName = m.QueueName,
                MessageType = m.MessageType,
                ErrorMessage = m.ErrorMessage,
                RetryCount = m.RetryCount,
                FailedAt = m.FailedAt,
                RetriedAt = m.RetriedAt,
                RetriedBy = m.RetriedBy,
                Status = m.Status.ToString()
            }).ToList(),
            TotalCount = totalCount,
            NextCursor = nextCursor
        };

        return Ok(response);
    }

    /// <summary>
    /// Get a specific DLQ message by ID (includes full message body)
    /// </summary>
    [HttpGet("messages/{id}")]
    [ProducesResponseType(typeof(DlqMessageDetailDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetMessageById(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var message = await _dlqService.GetMessageByIdAsync(id, cancellationToken);

            var response = new DlqMessageDetailDto
            {
                Id = message.Id,
                QueueName = message.QueueName,
                MessageType = message.MessageType,
                MessageBody = message.MessageBody,
                ErrorMessage = message.ErrorMessage,
                StackTrace = message.StackTrace,
                RetryCount = message.RetryCount,
                FailedAt = message.FailedAt,
                RetriedAt = message.RetriedAt,
                RetriedBy = message.RetriedBy,
                Status = message.Status.ToString()
            };

            return Ok(response);
        }
        catch (InvalidOperationException)
        {
            return NotFound(new { error = $"DLQ message not found: {id}" });
        }
    }

    /// <summary>
    /// Retry a specific DLQ message
    /// </summary>
    [HttpPost("messages/{id}/retry")]
    [ProducesResponseType(typeof(RetryResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> RetryMessage(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        try
        {
            // Get admin user from claims (simplified - in production, extract from JWT)
            var retriedBy = User.Identity?.Name ?? "Admin";

            await _dlqService.RetryMessageAsync(id, retriedBy, cancellationToken);

            return Ok(new RetryResponse
            {
                Success = true,
                MessageId = id,
                RetriedAt = DateTime.UtcNow
            });
        }
        catch (InvalidOperationException ex) when (ex.Message.Contains("not found"))
        {
            return NotFound(new { error = ex.Message });
        }
        catch (InvalidOperationException ex) when (ex.Message.Contains("already retried"))
        {
            return Conflict(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to retry DLQ message: {MessageId}", id);
            return StatusCode(500, new { error = "Failed to retry message" });
        }
    }

    /// <summary>
    /// Bulk retry DLQ messages
    /// </summary>
    [HttpPost("messages/bulk-retry")]
    [ProducesResponseType(typeof(BulkRetryResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> BulkRetry(
        [FromBody] BulkRetryRequest request,
        CancellationToken cancellationToken = default)
    {
        var retriedBy = User.Identity?.Name ?? "Admin";

        var (retriedCount, failedCount, errors) = await _dlqService.BulkRetryAsync(
            request.QueueName,
            request.Status,
            request.MaxCount ?? 50,
            retriedBy,
            cancellationToken);

        return Ok(new BulkRetryResponse
        {
            RetriedCount = retriedCount,
            FailedCount = failedCount,
            Errors = errors.Select(e => new BulkRetryError
            {
                MessageId = e.MessageId,
                Error = e.Error
            }).ToList()
        });
    }

    /// <summary>
    /// Delete a DLQ message (soft delete - marks as deleted)
    /// </summary>
    [HttpDelete("messages/{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteMessage(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        try
        {
            await _dlqService.DeleteMessageAsync(id, cancellationToken);
            return NoContent();
        }
        catch (InvalidOperationException)
        {
            return NotFound(new { error = $"DLQ message not found: {id}" });
        }
    }
}

// DTOs
public class DlqMessagesResponse
{
    public List<DlqMessageDto> Messages { get; set; } = new();
    public int TotalCount { get; set; }
    public string? NextCursor { get; set; }
}

public class DlqMessageDto
{
    public Guid Id { get; set; }
    public string QueueName { get; set; } = string.Empty;
    public string MessageType { get; set; } = string.Empty;
    public string ErrorMessage { get; set; } = string.Empty;
    public int RetryCount { get; set; }
    public DateTime FailedAt { get; set; }
    public DateTime? RetriedAt { get; set; }
    public string? RetriedBy { get; set; }
    public string Status { get; set; } = string.Empty;
}

public class DlqMessageDetailDto : DlqMessageDto
{
    public string MessageBody { get; set; } = string.Empty;
    public string? StackTrace { get; set; }
}

public class RetryResponse
{
    public bool Success { get; set; }
    public Guid MessageId { get; set; }
    public DateTime RetriedAt { get; set; }
}

public class BulkRetryRequest
{
    public string? QueueName { get; set; }
    public DlqStatus? Status { get; set; }
    public int? MaxCount { get; set; }
}

public class BulkRetryResponse
{
    public int RetriedCount { get; set; }
    public int FailedCount { get; set; }
    public List<BulkRetryError> Errors { get; set; } = new();
}

public class BulkRetryError
{
    public Guid MessageId { get; set; }
    public string Error { get; set; } = string.Empty;
}
