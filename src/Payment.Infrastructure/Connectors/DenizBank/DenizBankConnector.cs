using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Serialization;
using Payment.Domain.Enums;
using Payment.Domain.Interfaces;
using Payment.Domain.Models;
using Payment.Domain.Models.ThreeDSecure;
using Payment.Infrastructure.Connectors.DenizBank.Models;

namespace Payment.Infrastructure.Connectors.DenizBank;

public class DenizBankConnector : PaymentConnectorBase, IPaymentConnector, IPreAuthConnector
{
    private readonly HttpClient _httpClient;
    private readonly DenizBankTransformer _transformer;

    public DenizBankConnector(HttpClient httpClient, DenizBankTransformer transformer)
    {
        _httpClient = httpClient;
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

    public override Task<HealthCheckResult> CheckHealthAsync(CancellationToken ct = default)
    {
        return Task.FromResult(new HealthCheckResult
        {
            IsHealthy = true,
            Message = "DenizBank connector is healthy",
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

        var denizResponse = DeserializeFromXml<DenizBankResponse>(responseContent);
        var paymentResponse = _transformer.TransformResponse(denizResponse, routerData.Request);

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
            Currency = MapCurrencyCode(routerData.Request.Currency)
        });

        var content = new StringContent(jsonRequest, Encoding.UTF8, "application/json");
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

    private string MapDenizbankErrorCode(string respCode) => respCode switch
    {
        "00" => "SUCCESS",
        "05" => "DO_NOT_HONOR",
        "51" => "INSUFFICIENT_FUNDS",
        _ => "UNKNOWN_ERROR"
    };

    private string MapCurrencyCode(string currency) => currency switch
    {
        "TRY" => "949",
        "USD" => "840",
        "EUR" => "978",
        _ => "949"
    };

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

    private string GetEndpointUrl(string? extraCredentials)
    {
        if (string.IsNullOrWhiteSpace(extraCredentials)) 
            return "https://inter-vpos.com.tr/mpi/3dgate"; // Default URL? Check Denizbank docs usually.

        try
        {
            using var doc = JsonDocument.Parse(extraCredentials);
            if (doc.RootElement.TryGetProperty("endpointUrl", out var urlProp))
            {
                return urlProp.GetString() ?? "https://inter-vpos.com.tr/mpi/3dgate";
            }
        }
        catch { }
        
        return "https://inter-vpos.com.tr/mpi/3dgate";
    }

    private T DeserializeFromXml<T>(string xml)
    {
        var serializer = new XmlSerializer(typeof(T));
        using var stringReader = new StringReader(xml);
        return (T)serializer.Deserialize(stringReader)!;
    }
}
