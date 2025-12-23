using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Serialization;
using Payment.Domain.Enums;
using Payment.Domain.Interfaces;
using Payment.Domain.Models;
using Payment.Domain.Models.ThreeDSecure;
using Payment.Infrastructure.Connectors.IsBank.Models;

namespace Payment.Infrastructure.Connectors.IsBank;

public class IsBankConnector : PaymentConnectorBase, IPaymentConnector, IPreAuthConnector
{
    private readonly HttpClient _httpClient;
    private readonly IsBankTransformer _transformer;

    public IsBankConnector(HttpClient httpClient, IsBankTransformer transformer)
    {
        _httpClient = httpClient;
        _transformer = transformer;
    }

    public override Guid ConnectorConfigId => Guid.Empty;
    public override string ConnectorName => "IsBank";
    public override ConnectorType ConnectorType => ConnectorType.IsBankVPOS; // Using existing IsBankVPOS enum
    public override IReadOnlyList<string> SupportedCurrencies => new[] { "TRY", "USD", "EUR" };
    public override IReadOnlyList<string> SupportedCardBrands => new[] { "Visa", "MasterCard", "Troy" };
    public override IReadOnlyList<int> SupportedInstallments => new[] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12 };
    public override int TimeoutSeconds => 30;
    public override int RetryCount => 3;
    public override bool IsActive => true;

    public override Task<HealthCheckResult> CheckHealthAsync(CancellationToken ct = default)
    {
        return Task.FromResult(new HealthCheckResult
        {
            IsHealthy = true,
            Message = "IsBank connector is healthy",
            ConnectorName = ConnectorName,
            CheckedAt = DateTime.UtcNow
        });
    }

    public async Task<PaymentRouterData<PaymentRequest, PaymentResponse>> ProcessPaymentAsync(
        PaymentRouterData<PaymentRequest, PaymentResponse> routerData,
        CancellationToken ct = default)
    {
        var request = _transformer.TransformRequest(routerData.Request, routerData.ConnectorConfig);
        
        var xmlRequest = SerializeToXml(request);
        var content = new StringContent(xmlRequest, Encoding.UTF8, "application/xml");

        var endpointUrl = GetEndpointUrl(routerData.ConnectorConfig.ExtraCredentials);
        using var httpRequest = new HttpRequestMessage(HttpMethod.Post, endpointUrl);
        httpRequest.Content = content;

        if (Guid.TryParse(routerData.Request.TransactionId, out var txId))
        {
             httpRequest.Headers.Add("X-Transaction-Id", txId.ToString());
#if NET6_0_OR_GREATER
             httpRequest.Options.Set(Payment.Infrastructure.Services.Monitoring.HttpLogContext.TransactionIdKey, txId);
#endif
        }

        var response = await _httpClient.SendAsync(httpRequest, ct);
        var responseContent = await response.Content.ReadAsStringAsync(ct);

        var isBankResponse = DeserializeFromXml<IsBankResponse>(responseContent);
        var paymentResponse = _transformer.TransformResponse(isBankResponse, routerData.Request);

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
              <Currency>{MapCurrencyCode(routerData.Request.Currency)}</Currency>
            </CC5Request>";

        var content = new StringContent(xmlRequest, Encoding.UTF8, "application/xml");
        var endpointUrl = GetEndpointUrl(routerData.ConnectorConfig.ExtraCredentials);
        var httpRequest = new HttpRequestMessage(HttpMethod.Post, endpointUrl);
        httpRequest.Content = content;

        if (Guid.TryParse(routerData.FlowId, out var txId))
        {
             httpRequest.Headers.Add("X-Transaction-Id", txId.ToString());
#if NET6_0_OR_GREATER
             httpRequest.Options.Set(Payment.Infrastructure.Services.Monitoring.HttpLogContext.TransactionIdKey, txId);
#endif
        }

        var response = await _httpClient.SendAsync(httpRequest, ct); // _httpClient.PostAsync(endpointUrl, content, ct);
        var responseContent = await response.Content.ReadAsStringAsync(ct);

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

    private string MapErrorCode(string procReturnCode) => procReturnCode switch
    {
        "00" => "SUCCESS",
        "51" => "INSUFFICIENT_FUNDS",
        "25" => "TRANSACTION_NOT_FOUND",
        "96" => "SYSTEM_ERROR",
        _ => "UNKNOWN_ERROR"
    };

    private string MapCurrencyCode(string currency) => currency switch
    {
        "TRY" => "949",
        "USD" => "840",
        "EUR" => "978",
        _ => "949"
    };

    private string? ExtractXmlValue(string xml, string tagName)
    {
        var pattern = $"<{tagName}>([^<]+)</{tagName}>";
        var match = System.Text.RegularExpressions.Regex.Match(xml, pattern);
        return match.Success ? match.Groups[1].Value : null;
    }

    private string GetEndpointUrl(string? extraCredentials)
    {
        if (string.IsNullOrWhiteSpace(extraCredentials)) 
            return "https://trkvpos.isbank.com.tr/fim/api";

        try
        {
            using var doc = JsonDocument.Parse(extraCredentials);
            if (doc.RootElement.TryGetProperty("endpointUrl", out var urlProp))
            {
                return urlProp.GetString() ?? "https://trkvpos.isbank.com.tr/fim/api";
            }
        }
        catch { }
        
        return "https://trkvpos.isbank.com.tr/fim/api";
    }

    private string SerializeToXml<T>(T obj)
    {
        var settings = new XmlWriterSettings
        {
            OmitXmlDeclaration = true,
            Indent = false,
            Encoding = new UTF8Encoding(false)
        };

        var namespaces = new XmlSerializerNamespaces();
        namespaces.Add("", "");

        using var stringWriter = new StringWriter();
        using var xmlWriter = XmlWriter.Create(stringWriter, settings);
        
        var serializer = new XmlSerializer(typeof(T));
        serializer.Serialize(xmlWriter, obj, namespaces);
        
        return stringWriter.ToString();
    }

    private T DeserializeFromXml<T>(string xml)
    {
        var serializer = new XmlSerializer(typeof(T));
        using var stringReader = new StringReader(xml);
        return (T)serializer.Deserialize(stringReader)!;
    }
}
