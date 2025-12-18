using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Payment.Domain.Interfaces;
using Payment.Infrastructure.Services.Settlement;

namespace Payment.Workflow.Workers;

/// <summary>
/// Background worker that runs settlement calculations on a schedule.
/// </summary>
public class SettlementWorker : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly SettlementOptions _options;
    private readonly ILogger<SettlementWorker> _logger;

    public SettlementWorker(
        IServiceProvider serviceProvider,
        IOptions<SettlementOptions> options,
        ILogger<SettlementWorker> logger)
    {
        _serviceProvider = serviceProvider;
        _options = options.Value;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        if (!_options.Enabled)
        {
            _logger.LogInformation("Settlement worker is disabled");
            return;
        }

        _logger.LogInformation(
            "Settlement worker started. Scheduled hour: {Hour} UTC",
            _options.ScheduledHourUtc);

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                var nextRun = GetNextRunTime();
                var delay = nextRun - DateTime.UtcNow;

                if (delay > TimeSpan.Zero)
                {
                    _logger.LogInformation("Next settlement run scheduled for {NextRun}", nextRun);
                    await Task.Delay(delay, stoppingToken);
                }

                if (stoppingToken.IsCancellationRequested) break;

                await RunSettlementAsync(stoppingToken);
            }
            catch (TaskCanceledException)
            {
                // Normal shutdown
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Settlement job failed");
                // Wait before retrying on error
                await Task.Delay(TimeSpan.FromMinutes(5), stoppingToken);
            }
        }

        _logger.LogInformation("Settlement worker stopped");
    }

    private async Task RunSettlementAsync(CancellationToken cancellationToken)
    {
        using var scope = _serviceProvider.CreateScope();
        var settlementService = scope.ServiceProvider.GetRequiredService<ISettlementService>();

        // Calculate settlement for yesterday (or configured lookback period)
        var endDate = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(-1));
        var startDate = endDate.AddDays(-(_options.DefaultLookbackDays - 1));

        _logger.LogInformation(
            "Running scheduled settlement for {StartDate} to {EndDate}",
            startDate, endDate);

        var result = await settlementService.CalculateSettlementsAsync(
            startDate,
            endDate,
            merchantId: null,
            cancellationToken);

        if (result.IsSuccess)
        {
            var settlements = result.Data!;
            var totalNet = settlements.Sum(s => s.NetAmount);
            
            _logger.LogInformation(
                "Settlement completed. Created {Count} settlements, TotalNet={TotalNet:C}",
                settlements.Count,
                totalNet);

            foreach (var settlement in settlements)
            {
                _logger.LogInformation(
                    "Settlement for merchant {MerchantId}: Gross={Gross:C}, Commission={Commission:C}, Net={Net:C}",
                    settlement.MerchantId,
                    settlement.GrossAmount,
                    settlement.TotalCommission,
                    settlement.NetAmount);
            }
        }
        else
        {
            _logger.LogError("Settlement failed: {Error}", result.ErrorMessage);
        }
    }

    private DateTime GetNextRunTime()
    {
        var now = DateTime.UtcNow;
        var targetHour = _options.ScheduledHourUtc;

        var todayAtTargetHour = new DateTime(now.Year, now.Month, now.Day, targetHour, 0, 0, DateTimeKind.Utc);

        if (now < todayAtTargetHour)
        {
            return todayAtTargetHour;
        }
        else
        {
            return todayAtTargetHour.AddDays(1);
        }
    }
}
