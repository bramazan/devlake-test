using System.Text;
using Microsoft.Extensions.Logging;
using Payment.Domain.Enums;
using Payment.Domain.Interfaces;
using Payment.Domain.Models;
using Payment.Domain.Models.ThreeDSecure;
using Payment.Infrastructure.Connectors.Base;
using Payment.Infrastructure.Connectors.IsBank.Models;

namespace Payment.Infrastructure.Connectors.IsBank;

public class IsBankConnector : XmlConnectorBase, IPaymentConnector, IPreAuthConnector
{
    private readonly IsBankTransformer _transformer;

    public IsBankConnector(
        HttpClient httpClient, 
        IsBankTransformer transformer, 
        ILogger<IsBankConnector> logger,
        ICurrencyService currencyService)
        : base(httpClient, logger, currencyService)
    {
        _transformer = transformer;
    }

    public override Guid ConnectorConfigId => Guid.Empty;
    public override string ConnectorName => "IsBank";
    public override ConnectorType ConnectorType => ConnectorType.IsBankVPOS;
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
            ?? throw new InvalidOperationException("API endpoint URL is not configured for IsBank connector");

        Guid.TryParse(routerData.Request.TransactionId, out var txId);
        var responseContent = await SendXmlRequestAsync(request, endpointUrl, txId, ct);

        var isBankResponse = DeserializeFromXml<IsBankResponse>(responseContent);
        var paymentResponse = _transformer.TransformResponse(isBankResponse!, routerData.Request);

        routerData.Response = paymentResponse;
        return routerData;
    }

    public Task<PaymentRouterData<string, PaymentResponse>> QueryPaymentAsync(
        string transactionId,
        CancellationToken ct = default)
    {
        throw new NotImplementedException("QueryPaymentAsync is not implemented for IsBank yet.");
    }

    public Task<PaymentRouterData<ThreeDSecureInitRequest, ThreeDSecureInitResponse>> Initialize3DSecureAsync(
        PaymentRouterData<ThreeDSecureInitRequest, ThreeDSecureInitResponse> routerData,
        CancellationToken ct = default)
    {
        throw new NotImplementedException("Initialize3DSecureAsync is not implemented for IsBank yet.");
    }

    public Task<PaymentRouterData<ThreeDSecureCompleteRequest, PaymentResponse>> Complete3DSecureAsync(
        PaymentRouterData<ThreeDSecureCompleteRequest, PaymentResponse> routerData,
        CancellationToken ct = default)
    {
        throw new NotImplementedException("Complete3DSecureAsync is not implemented for IsBank yet.");
    }

    public Task<ThreeDSecureVerificationResult> Verify3DSecureCallbackAsync(
        ThreeDSecureCallbackData callbackData,
        CancellationToken ct = default)
    {
        throw new NotImplementedException("Verify3DSecureCallbackAsync is not implemented for IsBank yet.");
    }

    public async Task<PaymentRouterData<CaptureRequest, CaptureResponse>> ProcessCaptureAsync(
        PaymentRouterData<CaptureRequest, CaptureResponse> routerData,
        CancellationToken ct = default)
    {
        // IsBank uses Nestpay protocol - PostAuth
        var username = routerData.ConnectorConfig.Username ?? string.Empty;
        var password = routerData.ConnectorConfig.Password ?? string.Empty;
        var terminalId = routerData.ConnectorConfig.TerminalId ?? string.Empty;
        var xmlRequest = $@"
            <CC5Request>
              <Name>{username}</Name>
              <Password>{password}</Password>
              <ClientId>{terminalId}</ClientId>
              <OrderId>{routerData.Request.ProviderTransactionId}</OrderId>
              <Type>PostAuth</Type>
              <Total>{routerData.Request.Amount:F2}</Total>
              <Currency>{GetNumericCurrencyCode(routerData.Request.Currency)}</Currency>
            </CC5Request>";

        var endpointUrl = routerData.ConnectorConfig.ApiEndpointUrl
            ?? throw new InvalidOperationException("API endpoint URL is not configured for IsBank connector");

        Guid.TryParse(routerData.FlowId, out var txId);
        var responseContent = await SendRawRequestAsync(xmlRequest, "application/xml", endpointUrl, txId, ct);

        var captureResponse = ParseIsBankCaptureResponse(responseContent, routerData.Request.Amount);
        routerData.Response = captureResponse;
        return routerData;
    }

    private CaptureResponse ParseIsBankCaptureResponse(string responseContent, decimal requestedAmount)
    {
        if (responseContent.Contains("<ProcReturnCode>00</ProcReturnCode>") && responseContent.Contains("<Response>Approved</Response>"))
        {
            var transId = ExtractXmlValue(responseContent, "TransId");
            return new CaptureResponse
            {
                Success = true,
                ConnectorCaptureId = transId ?? "UNKNOWN",
                CapturedAmount = requestedAmount
            };
        }

        var errorCode = ExtractXmlValue(responseContent, "ProcReturnCode") ?? "99";
        var errorMessage = ExtractXmlValue(responseContent, "ErrMsg") ?? "Capture failed";

        return new CaptureResponse
        {
            Success = false,
            Error = new PaymentError
            {
                Code = MapErrorCode(errorCode),
                Message = errorMessage,
                ConnectorCode = errorCode,
                ConnectorMessage = errorMessage
            }
        };
    }

    private static string MapErrorCode(string procReturnCode) => procReturnCode switch
    {
        "00" => "SUCCESS",
        "51" => "INSUFFICIENT_FUNDS",
        "25" => "TRANSACTION_NOT_FOUND",
        "96" => "SYSTEM_ERROR",
        _ => "UNKNOWN_ERROR"
    };

}
