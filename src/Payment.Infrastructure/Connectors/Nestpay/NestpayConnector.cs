using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Serialization;
using Payment.Domain.Enums;
using Payment.Domain.Interfaces;
using Payment.Domain.Models;
using Payment.Domain.Models.ThreeDSecure;
using Payment.Infrastructure.Connectors.Nestpay.Models;

namespace Payment.Infrastructure.Connectors.Nestpay;

public class NestpayConnector : PaymentConnectorBase, IPaymentConnector, IPreAuthConnector

{
    private readonly HttpClient _httpClient;
    private readonly NestpayTransformer _transformer;

    public NestpayConnector(HttpClient httpClient, NestpayTransformer transformer)
    {
        _httpClient = httpClient;
        _transformer = transformer;
    }

    public override Guid ConnectorConfigId => Guid.Empty; // Not used in this context
    public override string ConnectorName => "Nestpay";
    public override ConnectorType ConnectorType => ConnectorType.Nestpay;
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
            Message = "Nestpay connector is healthy",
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
        
        var httpRequest = new HttpRequestMessage(HttpMethod.Post, endpointUrl);
        httpRequest.Content = content;
        
        if (Guid.TryParse(routerData.Request.TransactionId, out var txId))
        {
            // Use Header for reliable propagation across middleware/handlers
            httpRequest.Headers.Add("X-Transaction-Id", txId.ToString());
            
            // Also keep Options for debug or if header is stripped
#if NET6_0_OR_GREATER
            httpRequest.Options.Set(Payment.Infrastructure.Services.Monitoring.HttpLogContext.TransactionIdKey, txId);
#endif
        }

        var response = await _httpClient.SendAsync(httpRequest, ct);
        var responseContent = await response.Content.ReadAsStringAsync(ct);

        var cc5Response = DeserializeFromXml<CC5Response>(responseContent);
        var paymentResponse = _transformer.TransformResponse(cc5Response, routerData.Request);

        routerData.Response = paymentResponse;
        return routerData;
    }

    public Task<PaymentRouterData<string, PaymentResponse>> QueryPaymentAsync(
        string transactionId,
        CancellationToken ct = default)
    {
        throw new NotImplementedException("QueryPaymentAsync is not implemented for Nestpay yet.");
    }

    public Task<PaymentRouterData<ThreeDSecureInitRequest, ThreeDSecureInitResponse>> Initialize3DSecureAsync(
        PaymentRouterData<ThreeDSecureInitRequest, ThreeDSecureInitResponse> routerData,
        CancellationToken ct = default)
    {
        throw new NotImplementedException("Initialize3DSecureAsync is not implemented for Nestpay yet.");
    }

    public Task<PaymentRouterData<ThreeDSecureCompleteRequest, PaymentResponse>> Complete3DSecureAsync(
        PaymentRouterData<ThreeDSecureCompleteRequest, PaymentResponse> routerData,
        CancellationToken ct = default)
    {
        throw new NotImplementedException("Complete3DSecureAsync is not implemented for Nestpay yet.");
    }

    public Task<ThreeDSecureVerificationResult> Verify3DSecureCallbackAsync(
        ThreeDSecureCallbackData callbackData,
        CancellationToken ct = default)
    {
        throw new NotImplementedException("Verify3DSecureCallbackAsync is not implemented for Nestpay yet.");
    }

    public async Task<PaymentRouterData<CaptureRequest, CaptureResponse>> ProcessCaptureAsync(
        PaymentRouterData<CaptureRequest, CaptureResponse> routerData,
        CancellationToken ct = default)
    {
        var request = new CC5Request
        {
            Name = routerData.ConnectorConfig.Username ?? string.Empty,
            Password = routerData.ConnectorConfig.Password ?? string.Empty,
            ClientId = routerData.ConnectorConfig.TerminalId ?? string.Empty,
            OrderId = routerData.Request.ProviderTransactionId,
            Type = "PostAuth",
            Total = routerData.Request.Amount.ToString("F2"),
            Currency = GetCurrencyCode(routerData.Request.Currency)
        };

        var xmlRequest = SerializeToXml(request);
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

        var cc5Response = DeserializeFromXml<CC5Response>(responseContent);

        routerData.Response = TransformCaptureResponse(cc5Response, routerData.Request.Amount);
        return routerData;
    }

    private string GetEndpointUrl(string? extraCredentials)
    {
        if (string.IsNullOrWhiteSpace(extraCredentials)) 
            return "https://entegrasyon.asseco-see.com.tr/fim/api";

        try
        {
            using var doc = JsonDocument.Parse(extraCredentials);
            if (doc.RootElement.TryGetProperty("endpointUrl", out var urlProp))
            {
                return urlProp.GetString() ?? "https://entegrasyon.asseco-see.com.tr/fim/api";
            }
        }
        catch { }
        
        return "https://entegrasyon.asseco-see.com.tr/fim/api";
    }

    private CaptureResponse TransformCaptureResponse(CC5Response cc5Response, decimal requestedAmount)
    {
        if (cc5Response.ProcReturnCode == "00" && cc5Response.Response == "Approved")
        {
            return new CaptureResponse
            {
                Success = true,
                ConnectorCaptureId = cc5Response.TransId,
                CapturedAmount = requestedAmount
            };
        }

        return new CaptureResponse
        {
            Success = false,
            Error = new PaymentError
            {
                Code = MapErrorCode(cc5Response.ProcReturnCode),
                Message = cc5Response.ErrMsg ?? "Capture failed",
                ConnectorCode = cc5Response.ProcReturnCode,
                ConnectorMessage = cc5Response.ErrMsg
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

    private string GetCurrencyCode(string currency) => currency switch
    {
        "TRY" => "949",
        "USD" => "840",
        "EUR" => "978",
        _ => "949" // Default to TRY
    };

    private string SerializeToXml<T>(T obj)
    {
        var settings = new XmlWriterSettings
        {
            OmitXmlDeclaration = true,
            Indent = false,
            Encoding = new UTF8Encoding(false) // No BOM
        };

        var namespaces = new XmlSerializerNamespaces();
        namespaces.Add("", ""); // Remove namespaces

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
