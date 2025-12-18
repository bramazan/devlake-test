using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Payment.Domain.Interfaces;
using Payment.Infrastructure.Services.Reconciliation;

namespace Payment.Workflow.Workers;

/// <summary>
/// Background worker that runs ledger reconciliation on a schedule.
/// </summary>
public class ReconciliationWorker : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ReconciliationOptions _options;
    private readonly ILogger<ReconciliationWorker> _logger;

    public ReconciliationWorker(
        IServiceProvider serviceProvider,
        IOptions<ReconciliationOptions> options,
        ILogger<ReconciliationWorker> logger)
    {
        _serviceProvider = serviceProvider;
        _options = options.Value;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        if (!_options.Enabled)
        {
            _logger.LogInformation("Reconciliation worker is disabled");
            return;
        }

        _logger.LogInformation("Reconciliation worker started. Schedule: {Schedule}", _options.Schedule);

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                var nextRun = GetNextRunTime();
                var delay = nextRun - DateTime.UtcNow;
                
                if (delay > TimeSpan.Zero)
                {
                    _logger.LogInformation("Next reconciliation scheduled for {NextRun}", nextRun);
                    await Task.Delay(delay, stoppingToken);
                }

                if (stoppingToken.IsCancellationRequested) break;

                await RunReconciliationAsync(stoppingToken);
            }
            catch (TaskCanceledException)
            {
                // Normal shutdown
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Reconciliation job failed");
                // Wait a bit before retrying on error
                await Task.Delay(TimeSpan.FromMinutes(5), stoppingToken);
            }
        }

        _logger.LogInformation("Reconciliation worker stopped");
    }

    private async Task RunReconciliationAsync(CancellationToken cancellationToken)
    {
        using var scope = _serviceProvider.CreateScope();
        var reconciliationService = scope.ServiceProvider.GetRequiredService<IReconciliationService>();

        // Reconcile yesterday's transactions
        var endDate = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(-1));
        var startDate = endDate.AddDays(-(_options.DefaultLookbackDays - 1));

        _logger.LogInformation(
            "Running scheduled reconciliation for {StartDate} to {EndDate}",
            startDate, endDate);

        var result = await reconciliationService.RunReconciliationAsync(
            startDate, 
            endDate, 
            merchantId: null, 
            cancellationToken);

        if (result.IsSuccess)
        {
            var report = result.Data!;
            _logger.LogInformation(
                "Reconciliation completed. MatchRate: {MatchRate:F2}%, Discrepancies: {DiscrepancyCount}",
                report.MatchRate,
                report.Discrepancies.Count);

            if (!report.IsSuccessful)
            {
                _logger.LogWarning(
                    "Reconciliation found issues: Mismatches={Mismatch}, OrphanDB={OrphanDB}, OrphanLedger={OrphanLedger}",
                    report.MismatchCount,
                    report.OrphanDbCount,
                    report.OrphanLedgerCount);
            }
        }
        else
        {
            _logger.LogError("Reconciliation failed: {Error}", result.ErrorMessage);
        }
    }

    private DateTime GetNextRunTime()
    {
        // Simple implementation: run at 3 AM UTC daily
        // For production, use NCrontab or similar for proper cron parsing
        var now = DateTime.UtcNow;
        var targetHour = 3;
        
        var today3Am = new DateTime(now.Year, now.Month, now.Day, targetHour, 0, 0, DateTimeKind.Utc);
        
        if (now < today3Am)
        {
            return today3Am;
        }
        else
        {
            return today3Am.AddDays(1);
        }
    }
}
