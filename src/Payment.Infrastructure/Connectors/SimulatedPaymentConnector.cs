using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Payment.Domain.Entities;
using Payment.Domain.Enums;
using Payment.Domain.Interfaces;
using Payment.Domain.Models;
using Payment.Domain.Models.ThreeDSecure;

namespace Payment.Infrastructure.Connectors;

public class SimulatedPaymentConnector : PaymentConnectorBase, IPaymentConnector
{
    public override Guid ConnectorConfigId => Guid.Empty; // Dummy
    public override string ConnectorName => "Simulated Connector";
    public override ConnectorType ConnectorType => ConnectorType.Custom;
    public override IReadOnlyList<string> SupportedCurrencies => new[] { "TRY", "USD", "EUR" };
    public override IReadOnlyList<string> SupportedCardBrands => new[] { "Visa", "MasterCard" };
    public override IReadOnlyList<int> SupportedInstallments => new[] { 1, 2, 3, 6, 9, 12 };
    public override int TimeoutSeconds => 30;
    public override int RetryCount => 3;
    public override bool IsActive => true;

    public override Task<HealthCheckResult> CheckHealthAsync(CancellationToken ct = default)
    {
        return Task.FromResult(new HealthCheckResult
        {
            IsHealthy = true,
            Message = "Simulated connector is healthy",
            CheckedAt = DateTime.UtcNow
        });
    }

    public Task<PaymentRouterData<PaymentRequest, PaymentResponse>> ProcessPaymentAsync(
        PaymentRouterData<PaymentRequest, PaymentResponse> routerData,
        CancellationToken ct = default)
    {
        // Simulate success
        var response = new PaymentResponse
        {
            IsSuccess = true,
            TransactionId = routerData.Request.TransactionId,
            ConnectorPaymentId = Guid.NewGuid().ToString(),
        };
        
        routerData.Response = response;
        return Task.FromResult(routerData);
    }

    public Task<PaymentRouterData<string, PaymentResponse>> QueryPaymentAsync(
        string transactionId,
        CancellationToken ct = default)
    {
        var response = new PaymentResponse
        {
            IsSuccess = true,
            TransactionId = transactionId,
            ConnectorPaymentId = Guid.NewGuid().ToString(),
        };

        var routerData = new PaymentRouterData<string, PaymentResponse>
        {
            Response = response
        };
        
        return Task.FromResult(routerData);
    }

    public Task<PaymentRouterData<ThreeDSecureInitRequest, ThreeDSecureInitResponse>> Initialize3DSecureAsync(
        PaymentRouterData<ThreeDSecureInitRequest, ThreeDSecureInitResponse> routerData,
        CancellationToken ct = default)
    {
        var response = new ThreeDSecureInitResponse
        {
            HtmlContent = "<html><body><h1>Simulated 3D Secure</h1></body></html>",
            RedirectUrl = "https://example.com/3d-simulated"
        };

        routerData.Response = response;
        return Task.FromResult(routerData);
    }

    public Task<PaymentRouterData<ThreeDSecureCompleteRequest, PaymentResponse>> Complete3DSecureAsync(
        PaymentRouterData<ThreeDSecureCompleteRequest, PaymentResponse> routerData,
        CancellationToken ct = default)
    {
        var response = new PaymentResponse
        {
            IsSuccess = true,
            TransactionId = Guid.NewGuid().ToString(), 
            ConnectorPaymentId = Guid.NewGuid().ToString(),
        };

        routerData.Response = response;
        return Task.FromResult(routerData);
    }

    public Task<ThreeDSecureVerificationResult> Verify3DSecureCallbackAsync(
        ThreeDSecureCallbackData callbackData,
        CancellationToken ct = default)
    {
        return Task.FromResult(new ThreeDSecureVerificationResult
        {
            IsValid = true,
            MdStatus = "1",
            ErrorMessage = null
        });
    }
}
