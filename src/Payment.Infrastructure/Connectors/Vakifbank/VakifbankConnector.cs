using System.Text;
using Microsoft.Extensions.Logging;
using Payment.Domain.Enums;
using Payment.Domain.Interfaces;
using Payment.Domain.Models;
using Payment.Domain.Models.ThreeDSecure;
using Payment.Infrastructure.Connectors.Base;
using Payment.Infrastructure.Connectors.Vakifbank.Models;

namespace Payment.Infrastructure.Connectors.Vakifbank;

public class VakifbankConnector : XmlConnectorBase, IPaymentConnector, IPreAuthConnector
{
    private readonly VakifbankTransformer _transformer;

    public VakifbankConnector(
        HttpClient httpClient, 
        VakifbankTransformer transformer, 
        ILogger<VakifbankConnector> logger,
        ICurrencyService currencyService)
        : base(httpClient, logger, currencyService)
    {
        _transformer = transformer;
    }

    public override Guid ConnectorConfigId => Guid.Empty;
    public override string ConnectorName => "Vakifbank";
    public override ConnectorType ConnectorType => ConnectorType.Vakifbank;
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
            ?? throw new InvalidOperationException("API endpoint URL is not configured for Vakifbank connector");

        Guid.TryParse(routerData.Request.TransactionId, out var txId);
        var responseContent = await SendXmlRequestAsync(request, endpointUrl, txId, ct);

        var vakifbankResponse = DeserializeFromXml<VakifbankResponse>(responseContent);
        var paymentResponse = _transformer.TransformResponse(vakifbankResponse!, routerData.Request);

        routerData.Response = paymentResponse;
        return routerData;
    }

    public Task<PaymentRouterData<string, PaymentResponse>> QueryPaymentAsync(
        string transactionId,
        CancellationToken ct = default)
    {
        throw new NotImplementedException("QueryPaymentAsync is not implemented for Vakifbank yet.");
    }

    public Task<PaymentRouterData<ThreeDSecureInitRequest, ThreeDSecureInitResponse>> Initialize3DSecureAsync(
        PaymentRouterData<ThreeDSecureInitRequest, ThreeDSecureInitResponse> routerData,
        CancellationToken ct = default)
    {
        throw new NotImplementedException("Initialize3DSecureAsync is not implemented for Vakifbank yet.");
    }

    public Task<PaymentRouterData<ThreeDSecureCompleteRequest, PaymentResponse>> Complete3DSecureAsync(
        PaymentRouterData<ThreeDSecureCompleteRequest, PaymentResponse> routerData,
        CancellationToken ct = default)
    {
        throw new NotImplementedException("Complete3DSecureAsync is not implemented for Vakifbank yet.");
    }

    public Task<ThreeDSecureVerificationResult> Verify3DSecureCallbackAsync(
        ThreeDSecureCallbackData callbackData,
        CancellationToken ct = default)
    {
        throw new NotImplementedException("Verify3DSecureCallbackAsync is not implemented for Vakifbank yet.");
    }

    public async Task<PaymentRouterData<CaptureRequest, CaptureResponse>> ProcessCaptureAsync(
        PaymentRouterData<CaptureRequest, CaptureResponse> routerData,
        CancellationToken ct = default)
    {
        // Vakifbank GET 7/24 PostAuth request
        var merchantId = routerData.ConnectorConfig.StoreId ?? string.Empty;
        var terminalId = routerData.ConnectorConfig.TerminalId ?? string.Empty;
        var xmlRequest = $@"
            <VposRequest>
              <MbrId>{merchantId}</MbrId>
              <MerchantId>{terminalId}</MerchantId>
              <TransactionType>postauth</TransactionType>
              <ReferenceTransactionId>{routerData.Request.ProviderTransactionId}</ReferenceTransactionId>
              <Amount>{routerData.Request.Amount:F2}</Amount>
            </VposRequest>";

        var endpointUrl = routerData.ConnectorConfig.ApiEndpointUrl
            ?? throw new InvalidOperationException("API endpoint URL is not configured for Vakifbank connector");

        Guid.TryParse(routerData.FlowId, out var txId);
        var responseContent = await SendRawRequestAsync(xmlRequest, "application/xml", endpointUrl, txId, ct);

        var captureResponse = ParseVakifbankCaptureResponse(responseContent, routerData.Request.Amount);
        routerData.Response = captureResponse;
        return routerData;
    }

    private CaptureResponse ParseVakifbankCaptureResponse(string responseContent, decimal requestedAmount)
    {
        if (responseContent.Contains("<ResultCode>00</ResultCode>"))
        {
            var hostRefNum = ExtractXmlValue(responseContent, "HostRefNum");
            return new CaptureResponse
            {
                Success = true,
                ConnectorCaptureId = hostRefNum ?? "UNKNOWN",
                CapturedAmount = requestedAmount
            };
        }

        var errorCode = ExtractXmlValue(responseContent, "ResultCode") ?? "99";
        var errorMessage = ExtractXmlValue(responseContent, "ResultMessage") ?? "Capture failed";

        return new CaptureResponse
        {
            Success = false,
            Error = new PaymentError
            {
                Code = MapVakifbankErrorCode(errorCode),
                Message = errorMessage,
                ConnectorCode = errorCode,
                ConnectorMessage = errorMessage
            }
        };
    }

    private static string MapVakifbankErrorCode(string resultCode) => resultCode switch
    {
        "00" => "SUCCESS",
        "51" => "INSUFFICIENT_FUNDS",
        "12" => "INVALID_TRANSACTION",
        _ => "UNKNOWN_ERROR"
    };

}
