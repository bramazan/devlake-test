using System.Text;
using Microsoft.Extensions.Logging;
using Payment.Domain.Enums;
using Payment.Domain.Interfaces;
using Payment.Domain.Models;
using Payment.Domain.Models.ThreeDSecure;
using Payment.Infrastructure.Connectors.Base;
using Payment.Infrastructure.Connectors.Anadolubank.Models;

namespace Payment.Infrastructure.Connectors.Anadolubank;

public class AnadolubankConnector : XmlConnectorBase, IPaymentConnector, IPreAuthConnector
{
    private readonly AnadolubankTransformer _transformer;

    public AnadolubankConnector(
        HttpClient httpClient, 
        AnadolubankTransformer transformer, 
        ILogger<AnadolubankConnector> logger,
        ICurrencyService currencyService)
        : base(httpClient, logger, currencyService)
    {
        _transformer = transformer;
    }

    public override Guid ConnectorConfigId => Guid.Empty;
    public override string ConnectorName => "Anadolubank";
    public override ConnectorType ConnectorType => ConnectorType.Anadolubank;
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
            ?? throw new InvalidOperationException("API endpoint URL is not configured for Anadolubank connector");

        Guid.TryParse(routerData.Request.TransactionId, out var txId);
        var responseContent = await SendXmlRequestAsync(request, endpointUrl, txId, ct);

        var anadolubankResponse = DeserializeFromXml<AnadolubankResponse>(responseContent);
        var paymentResponse = _transformer.TransformResponse(anadolubankResponse!, routerData.Request);

        routerData.Response = paymentResponse;
        return routerData;
    }

    public Task<PaymentRouterData<string, PaymentResponse>> QueryPaymentAsync(
        string transactionId,
        CancellationToken ct = default)
    {
        throw new NotImplementedException("QueryPaymentAsync is not implemented for Anadolubank yet.");
    }

    public Task<PaymentRouterData<ThreeDSecureInitRequest, ThreeDSecureInitResponse>> Initialize3DSecureAsync(
        PaymentRouterData<ThreeDSecureInitRequest, ThreeDSecureInitResponse> routerData,
        CancellationToken ct = default)
    {
        throw new NotImplementedException("Initialize3DSecureAsync is not implemented for Anadolubank yet.");
    }

    public Task<PaymentRouterData<ThreeDSecureCompleteRequest, PaymentResponse>> Complete3DSecureAsync(
        PaymentRouterData<ThreeDSecureCompleteRequest, PaymentResponse> routerData,
        CancellationToken ct = default)
    {
        throw new NotImplementedException("Complete3DSecureAsync is not implemented for Anadolubank yet.");
    }

    public Task<ThreeDSecureVerificationResult> Verify3DSecureCallbackAsync(
        ThreeDSecureCallbackData callbackData,
        CancellationToken ct = default)
    {
        throw new NotImplementedException("Verify3DSecureCallbackAsync is not implemented for Anadolubank yet.");
    }

    public async Task<PaymentRouterData<CaptureRequest, CaptureResponse>> ProcessCaptureAsync(
        PaymentRouterData<CaptureRequest, CaptureResponse> routerData,
        CancellationToken ct = default)
    {
        // Anadolubank custom XML PostAuth request
        var merchantCode = routerData.ConnectorConfig.TerminalId ?? string.Empty;
        var xmlRequest = $@"
            <AnadolubankRequest>
              <MerchantCode>{merchantCode}</MerchantCode>
              <TransactionId>{routerData.Request.ProviderTransactionId}</TransactionId>
              <TransactionType>PostAuth</TransactionType>
              <Amount>{routerData.Request.Amount:F2}</Amount>
            </AnadolubankRequest>";

        var endpointUrl = routerData.ConnectorConfig.ApiEndpointUrl
            ?? throw new InvalidOperationException("API endpoint URL is not configured for Anadolubank connector");

        Guid.TryParse(routerData.FlowId, out var txId);
        var responseContent = await SendRawRequestAsync(xmlRequest, "application/xml", endpointUrl, txId, ct);

        var captureResponse = ParseAnadolubankCaptureResponse(responseContent, routerData.Request.Amount);
        routerData.Response = captureResponse;
        return routerData;
    }

    private CaptureResponse ParseAnadolubankCaptureResponse(string responseContent, decimal requestedAmount)
    {
        if (responseContent.Contains("<ResponseCode>0000</ResponseCode>"))
        {
            var transId = ExtractXmlValue(responseContent, "TransactionId");
            return new CaptureResponse
            {
                Success = true,
                ConnectorCaptureId = transId ?? "UNKNOWN",
                CapturedAmount = requestedAmount
            };
        }

        var errorCode = ExtractXmlValue(responseContent, "ResponseCode") ?? "9999";
        var errorMessage = ExtractXmlValue(responseContent, "ErrorMessage") ?? "Capture failed";

        return new CaptureResponse
        {
            Success = false,
            Error = new PaymentError
            {
                Code = MapAnadolubankErrorCode(errorCode),
                Message = errorMessage,
                ConnectorCode = errorCode,
                ConnectorMessage = errorMessage
            }
        };
    }

    private static string MapAnadolubankErrorCode(string responseCode) => responseCode switch
    {
        "0000" => "SUCCESS",
        "0051" => "INSUFFICIENT_FUNDS",
        "0025" => "TRANSACTION_NOT_FOUND",
        _ => "UNKNOWN_ERROR"
    };

}
