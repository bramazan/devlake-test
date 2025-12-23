using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Serialization;
using Payment.Domain.Enums;
using Payment.Domain.Interfaces;
using Payment.Domain.Models;
using Payment.Domain.Models.ThreeDSecure;
using Payment.Infrastructure.Connectors.Anadolubank.Models;

namespace Payment.Infrastructure.Connectors.Anadolubank;

public class AnadolubankConnector : PaymentConnectorBase, IPaymentConnector, IPreAuthConnector
{
    private readonly HttpClient _httpClient;
    private readonly AnadolubankTransformer _transformer;

    public AnadolubankConnector(HttpClient httpClient, AnadolubankTransformer transformer)
    {
        _httpClient = httpClient;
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

    public override Task<HealthCheckResult> CheckHealthAsync(CancellationToken ct = default)
    {
        return Task.FromResult(new HealthCheckResult
        {
            IsHealthy = true,
            Message = "Anadolubank connector is healthy",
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

        var anadolubankResponse = DeserializeFromXml<AnadolubankResponse>(responseContent);
        var paymentResponse = _transformer.TransformResponse(anadolubankResponse, routerData.Request);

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

        var response = await _httpClient.SendAsync(httpRequest, ct);
        var responseContent = await response.Content.ReadAsStringAsync(ct);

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

    private string MapAnadolubankErrorCode(string responseCode) => responseCode switch
    {
        "0000" => "SUCCESS",
        "0051" => "INSUFFICIENT_FUNDS",
        "0025" => "TRANSACTION_NOT_FOUND",
        _ => "UNKNOWN_ERROR"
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
            return "https://api.anadolubank.com.tr/vpos";

        try
        {
            using var doc = JsonDocument.Parse(extraCredentials);
            if (doc.RootElement.TryGetProperty("endpointUrl", out var urlProp))
            {
                return urlProp.GetString() ?? "https://api.anadolubank.com.tr/vpos";
            }
        }
        catch { }
        
        return "https://api.anadolubank.com.tr/vpos";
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
