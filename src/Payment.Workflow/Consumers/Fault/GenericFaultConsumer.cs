using MassTransit;
using Microsoft.Extensions.Logging;
using Payment.Application.Interfaces;
using Payment.Domain.Entities;
using Payment.Domain.Interfaces;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace Payment.Workflow.Consumers.Fault;

/// <summary>
/// Generic fault consumer that captures failed messages and persists them to DLQ
/// </summary>
public class GenericFaultConsumer<T> : IConsumer<Fault<T>> where T : class
{
    private readonly IRepository<DeadLetterMessage> _repository;
    private readonly IAppDbContext _dbContext;
    private readonly ILogger<GenericFaultConsumer<T>> _logger;

    public GenericFaultConsumer(
        IRepository<DeadLetterMessage> repository,
        IAppDbContext dbContext,
        ILogger<GenericFaultConsumer<T>> logger)
    {
        _repository = repository;
        _dbContext = dbContext;
        _logger = logger;
    }

    public async Task Consume(ConsumeContext<Fault<T>> context)
    {
        try
        {
            var faultedMessage = context.Message;
            var originalMessage = faultedMessage.Message;

            // Extract queue name from destination address
            var queueName = context.DestinationAddress?.AbsolutePath?.TrimStart('/') ?? "unknown";

            // Serialize message body and mask sensitive data
            var messageBody = JsonSerializer.Serialize(originalMessage);
            var maskedMessageBody = MaskSensitiveData(messageBody);

            // Aggregate error messages
            var errorMessages = faultedMessage.Exceptions
                .Select(e => e.Message)
                .ToList();
            var aggregatedError = string.Join("; ", errorMessages);

            // Get stack trace from first exception
            var stackTrace = faultedMessage.Exceptions.FirstOrDefault()?.StackTrace;

            // Get retry count from headers
            int retryCount = 0;
            if (context.Headers.TryGetHeader("MT-Redelivery-Count", out var retryCountObj) && retryCountObj != null)
            {
               int.TryParse(retryCountObj.ToString(), out retryCount);
            }

            // Create DLQ message
            var dlqMessage = new DeadLetterMessage(
                queueName: queueName,
                messageType: typeof(T).Name,
                messageBody: maskedMessageBody,
                errorMessage: aggregatedError,
                stackTrace: stackTrace,
                retryCount: retryCount
            );

            await _repository.AddAsync(dlqMessage);
            await _dbContext.SaveChangesAsync(context.CancellationToken);

            _logger.LogWarning(
                "Message moved to DLQ. MessageType: {MessageType}, QueueName: {QueueName}, Error: {Error}, RetryCount: {RetryCount}",
                typeof(T).Name, queueName, aggregatedError, retryCount);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to persist fault message to DLQ for message type: {MessageType}", typeof(T).Name);
            // Don't throw - we don't want to create an infinite loop
        }
    }

    private static string MaskSensitiveData(string data)
    {
        if (string.IsNullOrWhiteSpace(data))
            return data;

        // Mask PAN (Primary Account Number) - Keep first 6 and last 4 digits
        data = Regex.Replace(data, @"\b(\d{6})\d{6}(\d{4})\b", "$1******$2");

        // Mask CVV (3-4 digits)
        data = Regex.Replace(data, @"""cvv""\s*:\s*""\d{3,4}""", @"""cvv"":""***""", RegexOptions.IgnoreCase);

        // Mask email (keep first 2 chars and domain)
        data = Regex.Replace(data, @"\b([a-zA-Z0-9]{1,2})[a-zA-Z0-9._-]*@", "$1***@");

        // Mask phone numbers (keep first 3 and last 2 digits)
        data = Regex.Replace(data, @"\b(\d{3})\d{5,}(\d{2})\b", "$1*****$2");

        return data;
    }
}
