using System.Diagnostics;
using Payment.Application.Interfaces;

namespace Payment.Infrastructure.Services.Monitoring;

public class ConnectorMetricsLoggingHandler : DelegatingHandler
{
    private readonly IConnectorMetricsService _metrics;
    private readonly string _bankCode;

    public ConnectorMetricsLoggingHandler(IConnectorMetricsService metrics, string bankCode)
    {
        _metrics = metrics;
        _bankCode = bankCode;
    }

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var stopwatch = Stopwatch.StartNew();
        bool isSuccess = false;

        try
        {
            var response = await base.SendAsync(request, cancellationToken);
            isSuccess = response.IsSuccessStatusCode;
            return response;
        }
        catch (Exception)
        {
            isSuccess = false;
            throw;
        }
        finally
        {
            stopwatch.Stop();
            _metrics.RecordTransaction(_bankCode, isSuccess, stopwatch.Elapsed.TotalMilliseconds);
        }
    }
}
