using System.Text;
using Microsoft.Extensions.Logging;
using Payment.Domain.Enums;
using Payment.Domain.Interfaces;
using Payment.Domain.Models;
using Payment.Domain.Models.ThreeDSecure;
using Payment.Infrastructure.Connectors.Base;
using Payment.Infrastructure.Connectors.DenizBank.Models;

namespace Payment.Infrastructure.Connectors.DenizBank;

public class DenizBankConnector : XmlConnectorBase, IPaymentConnector, IPreAuthConnector
{
    private readonly DenizBankTransformer _transformer;

    public DenizBankConnector(
        HttpClient httpClient, 
        DenizBankTransformer transformer, 
        ILogger<DenizBankConnector> logger,
        ICurrencyService currencyService)
        : base(httpClient, logger, currencyService)
    {
        _transformer = transformer;
    }

    public override Guid ConnectorConfigId => Guid.Empty;
    public override string ConnectorName => "DenizBank";
    public override ConnectorType ConnectorType => ConnectorType.DenizBankVPOS;
    public override IReadOnlyList<string> SupportedCurrencies => new[] { "TRY", "USD", "EUR" };
    public override IReadOnlyList<string> SupportedCardBrands => new[] { "Visa", "MasterCard", "Troy" };
    public override IReadOnlyList<int> SupportedInstallments => new[] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12 };
    public override int TimeoutSeconds => 30;
    public override int RetryCount => 3;
    public override bool IsActive => true;

    // CheckHealthAsync inherited from XmlConnectorBase

    public async Task<PaymentRouterData<PaymentRequest, PaymentResponse>> ProcessPaymentAsync(
        PaymentRouterData<PaymentRequest, PaymentResponse> routerData,
        CancellationToken ct = default)
    {
        var request = _transformer.TransformRequest(routerData.Request, routerData.ConnectorConfig);
        var endpointUrl = routerData.ConnectorConfig.ApiEndpointUrl
            ?? throw new InvalidOperationException("API endpoint URL is not configured for DenizBank connector");

        Guid.TryParse(routerData.Request.TransactionId, out var txId);
        var responseContent = await SendXmlRequestAsync(request, endpointUrl, txId, ct);

        var denizResponse = DeserializeFromXml<DenizBankResponse>(responseContent);
        var paymentResponse = _transformer.TransformResponse(denizResponse!, routerData.Request);

        routerData.Response = paymentResponse;
        return routerData;
    }

    public Task<PaymentRouterData<string, PaymentResponse>> QueryPaymentAsync(
        string transactionId,
        CancellationToken ct = default)
    {
        throw new NotImplementedException("QueryPaymentAsync is not implemented for DenizBank yet.");
    }

    public Task<PaymentRouterData<ThreeDSecureInitRequest, ThreeDSecureInitResponse>> Initialize3DSecureAsync(
        PaymentRouterData<ThreeDSecureInitRequest, ThreeDSecureInitResponse> routerData,
        CancellationToken ct = default)
    {
        throw new NotImplementedException("Initialize3DSecureAsync is not implemented for DenizBank yet.");
    }

    public Task<PaymentRouterData<ThreeDSecureCompleteRequest, PaymentResponse>> Complete3DSecureAsync(
        PaymentRouterData<ThreeDSecureCompleteRequest, PaymentResponse> routerData,
        CancellationToken ct = default)
    {
        throw new NotImplementedException("Complete3DSecureAsync is not implemented for DenizBank yet.");
    }

    public Task<ThreeDSecureVerificationResult> Verify3DSecureCallbackAsync(
        ThreeDSecureCallbackData callbackData,
        CancellationToken ct = default)
    {
        throw new NotImplementedException("Verify3DSecureCallbackAsync is not implemented for DenizBank yet.");
    }

    public async Task<PaymentRouterData<CaptureRequest, CaptureResponse>> ProcessCaptureAsync(
        PaymentRouterData<CaptureRequest, CaptureResponse> routerData,
        CancellationToken ct = default)
    {
        // Denizbank InterVPOS JSON request
        var jsonRequest = System.Text.Json.JsonSerializer.Serialize(new
        {
            TxnType = "PostAuth",
            SecureType = "NonSecure",
            OrderId = routerData.Request.ProviderTransactionId,
            PurchAmount = routerData.Request.Amount.ToString("F2"),
            Currency = GetNumericCurrencyCode(routerData.Request.Currency)
        });

        var endpointUrl = routerData.ConnectorConfig.ApiEndpointUrl
            ?? throw new InvalidOperationException("API endpoint URL is not configured for DenizBank connector");

        Guid.TryParse(routerData.FlowId, out var txId);
        var responseContent = await SendRawRequestAsync(jsonRequest, "application/json", endpointUrl, txId, ct);

        var captureResponse = ParseDenizbankCaptureResponse(responseContent, routerData.Request.Amount);
        routerData.Response = captureResponse;
        return routerData;
    }

    private CaptureResponse ParseDenizbankCaptureResponse(string responseContent, decimal requestedAmount)
    {
        using var doc = System.Text.Json.JsonDocument.Parse(responseContent);
        var root = doc.RootElement;

        if (root.TryGetProperty("ResponseCode", out var respCode) && respCode.GetString() == "00")
        {
            var provisionNo = root.TryGetProperty("ProvisionNo", out var prov) ? prov.GetString() : "UNKNOWN";
            return new CaptureResponse
            {
                Success = true,
                ConnectorCaptureId = provisionNo,
                CapturedAmount = requestedAmount
            };
        }

        var errorCode = respCode.GetString() ?? "99";
        var errorMessage = root.TryGetProperty("ResponseMessage", out var msg) ? msg.GetString() : "Capture failed";

        return new CaptureResponse
        {
            Success = false,
            Error = new PaymentError
            {
                Code = MapDenizbankErrorCode(errorCode),
                Message = errorMessage,
                ConnectorCode = errorCode,
                ConnectorMessage = errorMessage
            }
        };
    }

    private static string MapDenizbankErrorCode(string respCode) => respCode switch
    {
        "00" => "SUCCESS",
        "05" => "DO_NOT_HONOR",
        "51" => "INSUFFICIENT_FUNDS",
        _ => "UNKNOWN_ERROR"
    };
}
