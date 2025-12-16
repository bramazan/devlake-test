using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore;
using Payment.Domain.Interfaces;
using Payment.Infrastructure.Persistence;
using Payment.Domain.Entities;

namespace Payment.Infrastructure.BackgroundJobs;

public class WebhookOutboxWorker : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<WebhookOutboxWorker> _logger;
    private const int MaxRetries = 5;

    public WebhookOutboxWorker(IServiceProvider serviceProvider, ILogger<WebhookOutboxWorker> logger)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("WebhookOutboxWorker is starting.");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await ProcessOutboxMessagesAsync(stoppingToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while processing webhook outbox messages.");
            }

            // Wait for 5 seconds before next poll
            await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
        }

        _logger.LogInformation("WebhookOutboxWorker is stopping.");
    }

    private async Task ProcessOutboxMessagesAsync(CancellationToken stoppingToken)
    {
        using var scope = _serviceProvider.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var webhookService = scope.ServiceProvider.GetRequiredService<IWebhookService>();

        // Fetch pending messages
        // Also could include failed ones that are eligible for retry
        var messages = await dbContext.WebhookOutboxMessages
            .Where(m => m.Status == WebhookStatus.Pending || 
                        (m.Status == WebhookStatus.Failed && m.RetryCount < MaxRetries))
            .OrderBy(m => m.OccurredOn)
            .Take(20) // Batch size
            .ToListAsync(stoppingToken);

        if (!messages.Any()) return;

        _logger.LogInformation("Found {Count} messages to process", messages.Count);

        foreach (var message in messages)
        {
            try
            {
                // Simple exponential backoff check for retries
                if (message.Status == WebhookStatus.Failed && message.LastAttempt.HasValue)
                {
                    var delay = TimeSpan.FromMinutes(Math.Pow(2, message.RetryCount)); // 1, 2, 4, 8...
                    if (DateTime.UtcNow < message.LastAttempt.Value.Add(delay))
                    {
                        continue; // Not ready for retry yet
                    }
                }

                await webhookService.SendWebhookAsync(message.EventType, message.Payload, message.MerchantId);

                message.Status = WebhookStatus.Published;
                message.LastAttempt = DateTime.UtcNow;
                _logger.LogInformation("Webhook {MessageId} sent successfully.", message.Id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send webhook {MessageId}.", message.Id);
                message.Status = WebhookStatus.Failed;
                message.RetryCount++;
                message.LastAttempt = DateTime.UtcNow;
            }
        }

        await dbContext.SaveChangesAsync(stoppingToken);
    }
}
