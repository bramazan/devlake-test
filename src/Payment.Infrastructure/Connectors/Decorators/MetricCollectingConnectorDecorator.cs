using System.Diagnostics;
using Payment.Domain.Interfaces;
using Payment.Domain.Models;
using Payment.Domain.Models.ThreeDSecure;

namespace Payment.Infrastructure.Connectors.Decorators;

public class MetricCollectingConnectorDecorator : IPaymentConnector
{
    private readonly IPaymentConnector _inner;
    private readonly IMetricsCollector _metrics;

    public MetricCollectingConnectorDecorator(IPaymentConnector inner, IMetricsCollector metrics)
    {
        _inner = inner;
        _metrics = metrics;
    }

    public Guid ConnectorConfigId => _inner.ConnectorConfigId;
    public string ConnectorName => _inner.ConnectorName;
    public Domain.Enums.ConnectorType ConnectorType => _inner.ConnectorType;
    public IReadOnlyList<string> SupportedCurrencies => _inner.SupportedCurrencies;
    public IReadOnlyList<string> SupportedCardBrands => _inner.SupportedCardBrands;
    public IReadOnlyList<int> SupportedInstallments => _inner.SupportedInstallments;
    public int TimeoutSeconds => _inner.TimeoutSeconds;
    public int RetryCount => _inner.RetryCount;
    public bool IsActive => _inner.IsActive;

    public Task<HealthCheckResult> CheckHealthAsync(CancellationToken ct = default) 
        => _inner.CheckHealthAsync(ct);

    public async Task<PaymentRouterData<PaymentRequest, PaymentResponse>> ProcessPaymentAsync(
        PaymentRouterData<PaymentRequest, PaymentResponse> routerData, CancellationToken ct = default)
    {
        var sw = Stopwatch.StartNew();
        var success = false;
        try
        {
            var result = await _inner.ProcessPaymentAsync(routerData, ct);
            success = result.Response?.IsSuccess ?? false;
            return result;
        }
        catch
        {
            success = false;
            throw; // Preserve stack trace
        }
        finally
        {
            sw.Stop();
            await _metrics.RecordTransactionAsync(ConnectorName, success, sw.ElapsedMilliseconds);
        }
    }

    public Task<PaymentRouterData<string, PaymentResponse>> QueryPaymentAsync(string transactionId, CancellationToken ct = default)
        => _inner.QueryPaymentAsync(transactionId, ct);

    public Task<PaymentRouterData<ThreeDSecureInitRequest, ThreeDSecureInitResponse>> Initialize3DSecureAsync(
        PaymentRouterData<ThreeDSecureInitRequest, ThreeDSecureInitResponse> routerData, CancellationToken ct = default)
        => _inner.Initialize3DSecureAsync(routerData, ct);

    public async Task<PaymentRouterData<ThreeDSecureCompleteRequest, PaymentResponse>> Complete3DSecureAsync(
        PaymentRouterData<ThreeDSecureCompleteRequest, PaymentResponse> routerData, CancellationToken ct = default)
    {
        var sw = Stopwatch.StartNew();
        var success = false;
        try
        {
            var result = await _inner.Complete3DSecureAsync(routerData, ct);
            success = result.Response?.IsSuccess ?? false;
            return result;
        }
        catch
        {
            success = false;
            throw;
        }
        finally
        {
            sw.Stop();
            await _metrics.RecordTransactionAsync(ConnectorName, success, sw.ElapsedMilliseconds);
        }
    }

    public Task<ThreeDSecureVerificationResult> Verify3DSecureCallbackAsync(ThreeDSecureCallbackData callbackData, CancellationToken ct = default)
        => _inner.Verify3DSecureCallbackAsync(callbackData, ct);
}
