using Payment.Application.Interfaces;

namespace Payment.Workflow.Workers;

public class SlaMonitorWorker : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<SlaMonitorWorker> _logger;
    private readonly TimeSpan _period = TimeSpan.FromMinutes(1); // Check every minute

    public SlaMonitorWorker(IServiceProvider serviceProvider, ILogger<SlaMonitorWorker> logger)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("SLA Monitor Worker started.");

        using var timer = new PeriodicTimer(_period);

        while (await timer.WaitForNextTickAsync(stoppingToken) && !stoppingToken.IsCancellationRequested)
        {
            try
            {
                using var scope = _serviceProvider.CreateScope();
                var slaService = scope.ServiceProvider.GetRequiredService<ISlaService>();

                await slaService.CheckSlaAsync(stoppingToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while checking SLA.");
            }
        }

        _logger.LogInformation("SLA Monitor Worker stopped.");
    }
}
