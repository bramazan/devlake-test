using System.Diagnostics;
using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using Payment.Domain.Entities;
using Payment.Domain.Enums;
using Payment.Domain.Interfaces;
using Payment.Domain.Models;
using Payment.Domain.Models.ThreeDSecure;
using Payment.Infrastructure.Services.Monitoring;

namespace Payment.Infrastructure.Connectors.Decorators;

public class LoggingConnectorDecorator : IPaymentGateway, IVoidGateway, IPreAuthGateway, IRefundGateway, IQueryGateway
{
    private readonly IPaymentGateway _inner;
    private readonly IServiceProvider _serviceProvider;
    private readonly string _bankCode;

    public LoggingConnectorDecorator(IPaymentGateway inner, IServiceProvider serviceProvider)
    {
        _inner = inner;
        _serviceProvider = serviceProvider;
        _bankCode = inner.GatewayName;
    }

    public Guid ConnectorConfigId => _inner.ConnectorConfigId;
    public string GatewayName => _inner.GatewayName;
    public ConnectorType ConnectorType => _inner.ConnectorType;
    public IReadOnlyList<string> SupportedCurrencies => _inner.SupportedCurrencies;
    public IReadOnlyList<string> SupportedCardBrands => _inner.SupportedCardBrands;
    public IReadOnlyList<int> SupportedInstallments => _inner.SupportedInstallments;
    public int TimeoutSeconds => _inner.TimeoutSeconds;
    public int RetryCount => _inner.RetryCount;
    public bool IsActive => _inner.IsActive;

    public Task<HealthCheckResult> CheckHealthAsync(CancellationToken ct = default) 
        => _inner.CheckHealthAsync(ct);

    public Task<PaymentRouterData<PaymentRequest, PaymentResponse>> ProcessPaymentAsync(
        PaymentRouterData<PaymentRequest, PaymentResponse> routerData, CancellationToken ct = default)
        => _inner.ProcessPaymentAsync(routerData, ct);

    public Task<PaymentRouterData<QueryRequest, QueryResponse>> QueryPaymentAsync(
        PaymentRouterData<QueryRequest, QueryResponse> routerData, CancellationToken ct = default)
    {
        if (_inner is IQueryGateway queryConnector)
        {
            return queryConnector.QueryPaymentAsync(routerData, ct);
        }
        throw new NotSupportedException($"Connector {_inner.GatewayName} does not support query operations");
    }


    public async Task<PaymentRouterData<ThreeDSecureInitRequest, ThreeDSecureInitResponse>> Initialize3DSecureAsync(
        PaymentRouterData<ThreeDSecureInitRequest, ThreeDSecureInitResponse> routerData, CancellationToken ct = default)
    {
        var stopwatch = Stopwatch.StartNew();
        var correlationId = Guid.NewGuid().ToString(); 

        Guid? transactionId = null;
        if (routerData.ConnectorMetadata.TryGetValue("TransactionId", out var tIdObj) 
            && Guid.TryParse(tIdObj?.ToString(), out var tId))
        {
            transactionId = tId;
        }

        var apiLog = new ApiLog(
            ApiDirection.OUTBOUND,
            $"{_bankCode}/3d-init",
            ApiHttpMethod.POST,
            transactionId,
            correlationId,
            _bankCode
        );

        string requestBody = JsonSerializer.Serialize(new 
        { 
            routerData.ConnectorConfig.Username,
            routerData.ConnectorConfig.TerminalId,
            Amount = routerData.Request.Amount,
            Currency = routerData.Request.Currency,
            Installment = routerData.Request.InstallmentCount,
            CardNumber = MaskCardNumber(routerData.Request.Card?.Number)
        });

        apiLog.SetRequestBody(requestBody);

        try
        {
            var result = await _inner.Initialize3DSecureAsync(routerData, ct);
            
            var responseBody = result.Response != null 
                ? JsonSerializer.Serialize(new { result.Response.Success, result.Response.HtmlContent, result.Response.RedirectUrl }) 
                : "null";

            apiLog.SetResponse(
                responseBody, 
                result.Response?.Success == true ? (short)200 : (short)400, 
                (int)stopwatch.ElapsedMilliseconds);

            return result;
        }
        catch (Exception ex)
        {
            apiLog.SetResponse(
                $"Exception: {ex.Message}", 
                500, 
                (int)stopwatch.ElapsedMilliseconds);
            throw;
        }
        finally
        {
            stopwatch.Stop();
            await SaveLogAsync(apiLog);
        }
    }

    public Task<PaymentRouterData<ThreeDSecureCompleteRequest, PaymentResponse>> Complete3DSecureAsync(
        PaymentRouterData<ThreeDSecureCompleteRequest, PaymentResponse> routerData, CancellationToken ct = default)
        => _inner.Complete3DSecureAsync(routerData, ct);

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

    private async Task SaveLogAsync(ApiLog log)
    {
        try 
        {
            using var scope = _serviceProvider.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<Payment.Infrastructure.Persistence.ApplicationDbContext>();
            dbContext.ApiLogs.Add(log);
            await dbContext.SaveChangesAsync();
        }
        catch (Exception ex)
        { 
            Console.WriteLine($"[LoggingConnectorDecorator] Failed to save log: {ex}");
        }
    }

    private string? MaskCardNumber(string? pan)
    {
        if (string.IsNullOrEmpty(pan) || pan.Length < 10) return pan;
        return pan.Substring(0, 6) + "******" + pan.Substring(pan.Length - 4);
    }
}
