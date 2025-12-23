using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Serialization;
using Payment.Domain.Enums;
using Payment.Domain.Interfaces;
using Payment.Domain.Models;
using Payment.Domain.Models.ThreeDSecure;
using Payment.Infrastructure.Connectors.Vakifbank.Models;

namespace Payment.Infrastructure.Connectors.Vakifbank;

public class VakifbankConnector : PaymentConnectorBase, IPaymentConnector, IPreAuthConnector
{
    private readonly HttpClient _httpClient;
    private readonly VakifbankTransformer _transformer;

    public VakifbankConnector(HttpClient httpClient, VakifbankTransformer transformer)
    {
        _httpClient = httpClient;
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

    public override Task<HealthCheckResult> CheckHealthAsync(CancellationToken ct = default)
    {
        return Task.FromResult(new HealthCheckResult
        {
            IsHealthy = true,
            Message = "Vakifbank connector is healthy",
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

        var vakifbankResponse = DeserializeFromXml<VakifbankResponse>(responseContent);
        var paymentResponse = _transformer.TransformResponse(vakifbankResponse, routerData.Request);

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

    private string MapVakifbankErrorCode(string resultCode) => resultCode switch
    {
        "00" => "SUCCESS",
        "51" => "INSUFFICIENT_FUNDS",
        "12" => "INVALID_TRANSACTION",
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
            return "https://onlineodeme.vakifbank.com.tr:4443/VposService/v3/Vposreq.aspx";

        try
        {
            using var doc = JsonDocument.Parse(extraCredentials);
            if (doc.RootElement.TryGetProperty("endpointUrl", out var urlProp))
            {
                return urlProp.GetString() ?? "https://onlineodeme.vakifbank.com.tr:4443/VposService/v3/Vposreq.aspx";
            }
        }
        catch { }
        
        return "https://onlineodeme.vakifbank.com.tr:4443/VposService/v3/Vposreq.aspx";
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
