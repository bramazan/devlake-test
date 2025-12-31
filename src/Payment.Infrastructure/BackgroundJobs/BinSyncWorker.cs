using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Payment.Infrastructure.BackgroundJobs;

public class BinSyncWorker : BackgroundService
{
    private readonly ILogger<BinSyncWorker> _logger;
    private readonly IServiceProvider _serviceProvider; // To resolve Scoped services like IBinService or Mediator
    private readonly TimeSpan _period = TimeSpan.FromHours(24); // Daily sync

    public BinSyncWorker(ILogger<BinSyncWorker> logger, IServiceProvider serviceProvider)
    {
        _logger = logger;
        _serviceProvider = serviceProvider;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Bin Sync Worker started.");

        using var timer = new PeriodicTimer(_period);
        while (true)
        {
            bool nextTick;
            try
            {
                nextTick = await timer.WaitForNextTickAsync(stoppingToken);
            }
            catch (OperationCanceledException)
            {
                return;
            }

            if (!nextTick)
            {
                return;
            }

            try
            {
                _logger.LogInformation("Starting BIN Sync...");
                await SyncBinsAsync(stoppingToken);
                _logger.LogInformation("BIN Sync completed.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during BIN Sync.");
            }
        }
    }

    private async Task SyncBinsAsync(CancellationToken cancellationToken)
    {
        // Placeholder for sync logic
        // 1. Fetch from External Source (IBinSource)
        // 2. Loop and Update/Create in DB using Mediator or Repository
        await Task.Delay(100, cancellationToken); // Simulate work
    }
}
