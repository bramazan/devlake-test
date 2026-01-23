using System.Diagnostics;
using Payment.Domain.Interfaces;
using Payment.Domain.Models;
using Payment.Domain.Models.ThreeDSecure;

namespace Payment.Infrastructure.Connectors.Decorators;

public class MetricCollectingConnectorDecorator : IPaymentGateway, IVoidGateway, IPreAuthGateway, IRefundGateway, IQueryGateway
{
    private readonly IPaymentGateway _inner;
    private readonly IMetricsCollector _metrics;

    public MetricCollectingConnectorDecorator(IPaymentGateway inner, IMetricsCollector metrics)
    {
        _inner = inner;
        _metrics = metrics;
    }

    public Guid ConnectorConfigId => _inner.ConnectorConfigId;
    public string GatewayName => _inner.GatewayName;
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
            throw;
        }
        finally
        {
            sw.Stop();
            await _metrics.RecordTransactionAsync(GatewayName, success, sw.ElapsedMilliseconds);
        }
    }

    public Task<PaymentRouterData<QueryRequest, QueryResponse>> QueryPaymentAsync(
        PaymentRouterData<QueryRequest, QueryResponse> routerData, CancellationToken ct = default)
    {
        if (_inner is IQueryGateway queryConnector)
        {
            return queryConnector.QueryPaymentAsync(routerData, ct);
        }
        throw new NotSupportedException($"Connector {_inner.GatewayName} does not support query operations");
    }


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
            await _metrics.RecordTransactionAsync(GatewayName, success, sw.ElapsedMilliseconds);
        }
    }

    public Task<ThreeDSecureVerificationResult> Verify3DSecureCallbackAsync(ThreeDSecureCallbackData callbackData, CancellationToken ct = default)
        => _inner.Verify3DSecureCallbackAsync(callbackData, ct);

    public Task<PaymentRouterData<VoidRequest, VoidResponse>> ProcessVoidAsync(
        PaymentRouterData<VoidRequest, VoidResponse> routerData, CancellationToken ct = default)
    {
        if (_inner is IVoidGateway voidConnector)
        {
            return voidConnector.ProcessVoidAsync(routerData, ct);
        }
        throw new NotSupportedException($"Connector {_inner.GatewayName} does not support void operations");
    }


    public Task<PaymentRouterData<PaymentRequest, PaymentResponse>> ProcessPreAuthAsync(
        PaymentRouterData<PaymentRequest, PaymentResponse> routerData, CancellationToken ct = default)
    {
        if (_inner is IPreAuthGateway preAuthConnector)
        {
            return preAuthConnector.ProcessPreAuthAsync(routerData, ct);
        }
        throw new NotSupportedException($"Connector {_inner.GatewayName} does not support pre-auth operations");
    }

    public Task<PaymentRouterData<CaptureRequest, CaptureResponse>> ProcessCaptureAsync(
        PaymentRouterData<CaptureRequest, CaptureResponse> routerData, CancellationToken ct = default)
    {
        if (_inner is IPreAuthGateway preAuthConnector)
        {
            return preAuthConnector.ProcessCaptureAsync(routerData, ct);
        }
        throw new NotSupportedException($"Connector {_inner.GatewayName} does not support capture operations");
    }

    public Task<PaymentRouterData<RefundRequest, RefundResponse>> ProcessRefundAsync(
        PaymentRouterData<RefundRequest, RefundResponse> routerData, CancellationToken ct = default)
    {
        if (_inner is IRefundGateway refundConnector)
        {
            return refundConnector.ProcessRefundAsync(routerData, ct);
        }
        throw new NotSupportedException($"Connector {_inner.GatewayName} does not support refund operations");
    }
}
