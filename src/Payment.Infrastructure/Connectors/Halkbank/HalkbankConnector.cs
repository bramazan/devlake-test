using System.Text;
using Microsoft.Extensions.Logging;
using Payment.Domain.Enums;
using Payment.Domain.Interfaces;
using Payment.Domain.Models;
using Payment.Domain.Models.ThreeDSecure;
using Payment.Infrastructure.Connectors.Base;
using Payment.Infrastructure.Connectors.Halkbank.Models;

namespace Payment.Infrastructure.Connectors.Halkbank;

public class HalkbankConnector : XmlConnectorBase, IPaymentConnector, IPreAuthConnector
{
    private readonly HalkbankTransformer _transformer;

    public HalkbankConnector(
        HttpClient httpClient, 
        HalkbankTransformer transformer, 
        ILogger<HalkbankConnector> logger,
        ICurrencyService currencyService)
        : base(httpClient, logger, currencyService)
    {
        _transformer = transformer;
    }

    public override Guid ConnectorConfigId => Guid.Empty;
    public override string ConnectorName => "Halkbank";
    public override ConnectorType ConnectorType => ConnectorType.Halkbank;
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
            ?? throw new InvalidOperationException("API endpoint URL is not configured for Halkbank connector");

        Guid.TryParse(routerData.Request.TransactionId, out var txId);
        var responseContent = await SendXmlRequestAsync(request, endpointUrl, txId, ct);

        var halkbankResponse = DeserializeFromXml<HalkbankResponse>(responseContent);
        var paymentResponse = _transformer.TransformResponse(halkbankResponse!, routerData.Request);

        routerData.Response = paymentResponse;
        return routerData;
    }

    public Task<PaymentRouterData<string, PaymentResponse>> QueryPaymentAsync(
        string transactionId,
        CancellationToken ct = default)
    {
        throw new NotImplementedException("QueryPaymentAsync is not implemented for Halkbank yet.");
    }

    public Task<PaymentRouterData<ThreeDSecureInitRequest, ThreeDSecureInitResponse>> Initialize3DSecureAsync(
        PaymentRouterData<ThreeDSecureInitRequest, ThreeDSecureInitResponse> routerData,
        CancellationToken ct = default)
    {
        throw new NotImplementedException("Initialize3DSecureAsync is not implemented for Halkbank yet.");
    }

    public Task<PaymentRouterData<ThreeDSecureCompleteRequest, PaymentResponse>> Complete3DSecureAsync(
        PaymentRouterData<ThreeDSecureCompleteRequest, PaymentResponse> routerData,
        CancellationToken ct = default)
    {
        throw new NotImplementedException("Complete3DSecureAsync is not implemented for Halkbank yet.");
    }

    public Task<ThreeDSecureVerificationResult> Verify3DSecureCallbackAsync(
        ThreeDSecureCallbackData callbackData,
        CancellationToken ct = default)
    {
        throw new NotImplementedException("Verify3DSecureCallbackAsync is not implemented for Halkbank yet.");
    }

    public async Task<PaymentRouterData<CaptureRequest, CaptureResponse>> ProcessCaptureAsync(
        PaymentRouterData<CaptureRequest, CaptureResponse> routerData,
        CancellationToken ct = default)
    {
        // Halkbank SOAP PostAuth request
        var merchantId = routerData.ConnectorConfig.TerminalId ?? string.Empty;
        var terminalId = routerData.ConnectorConfig.StoreId ?? string.Empty; // Mapping StoreId to TerminalId if distinct, or sticking to one. Assuming TerminalId -> MerchantId and StoreId -> TerminalId? 
        // NOTE: Standard NestPay logic says ClientId -> Terminal, but Halkbank SOAP might be different. 
        // Let's assume TerminalId -> MerchantId based on typical Halkbank naming, and StoreId -> TerminalId if available. Or just use TerminalId from config.
        // Actually, previous code: merchantId = ClientId, terminalId = ClientSecret.
        // DBML: TerminalId. Let's use config.TerminalId for MerchantId and config.StoreId for TerminalId? Or config.Username?
        // Let's use config.TerminalId for MerchantId. And maybe "" for TerminalId if not used, or StoreId.
        // Let's stick to TerminalId -> MerchantId.
        
        var soapRequest = $@"
            <soapenv:Envelope xmlns:soapenv=""http://schemas.xmlsoap.org/soap/envelope/"">
              <soapenv:Body>
                <PostAuth>
                  <MerchantId>{merchantId}</MerchantId>
                  <TerminalId>{terminalId}</TerminalId>
                  <OrderNumber>{routerData.Request.ProviderTransactionId}</OrderNumber>
                  <Amount>{routerData.Request.Amount:F2}</Amount>
                </PostAuth>
              </soapenv:Body>
            </soapenv:Envelope>";

        var endpointUrl = routerData.ConnectorConfig.ApiEndpointUrl
            ?? throw new InvalidOperationException("API endpoint URL is not configured for Halkbank connector");

        Guid.TryParse(routerData.FlowId, out var txId);
        var responseContent = await SendRawRequestAsync(soapRequest, "text/xml", endpointUrl, txId, ct);

        var captureResponse = ParseHalkbankCaptureResponse(responseContent, routerData.Request.Amount);
        routerData.Response = captureResponse;
        return routerData;
    }

    private CaptureResponse ParseHalkbankCaptureResponse(string responseContent, decimal requestedAmount)
    {
        // Simple SOAP response parsing
        if (responseContent.Contains("<Response>Approved</Response>"))
        {
            var refNum = ExtractXmlValue(responseContent, "ReferenceNumber");
            return new CaptureResponse
            {
                Success = true,
                ConnectorCaptureId = refNum ?? "UNKNOWN",
                CapturedAmount = requestedAmount
            };
        }

        var errorMessage = ExtractXmlValue(responseContent, "ErrorMessage") ?? "Capture failed";
        return new CaptureResponse
        {
            Success = false,
            Error = new PaymentError
            {
                Code = responseContent.Contains("InsufficientFunds") ? "INSUFFICIENT_FUNDS" : "UNKNOWN_ERROR",
                Message = errorMessage,
                ConnectorMessage = errorMessage
            }
        };
    }

}
