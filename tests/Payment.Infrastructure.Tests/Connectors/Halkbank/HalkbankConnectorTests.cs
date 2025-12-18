using System.Net;
using System.Text;
using Moq;
using Moq.Protected;
using Xunit;
using Payment.Domain.Models;
using Payment.Infrastructure.Connectors.Halkbank;

namespace Payment.Infrastructure.Tests.Connectors.Halkbank;

public class HalkbankConnectorTests
{
    private readonly Mock<HttpMessageHandler> _mockHttpMessageHandler;
    private readonly HttpClient _httpClient;
    private readonly HalkbankTransformer _transformer;
    private readonly HalkbankConnector _connector;

    public HalkbankConnectorTests()
    {
        _mockHttpMessageHandler = new Mock<HttpMessageHandler>();
        _httpClient = new HttpClient(_mockHttpMessageHandler.Object);
        _transformer = new HalkbankTransformer();
        _connector = new HalkbankConnector(_httpClient, _transformer);
    }

    [Fact]
    public async Task ProcessCaptureAsync_Success_ReturnsValidResponse()
    {
        // Arrange
        var responseXml = @"<?xml version=""1.0"" encoding=""utf-8""?>
            <soapenv:Envelope>
              <soapenv:Body>
                <PostAuthResponse>
                  <Response>Approved</Response>
                  <ReferenceNumber>HLK123456</ReferenceNumber>
                </PostAuthResponse>
              </soapenv:Body>
            </soapenv:Envelope>";

        _mockHttpMessageHandler.Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(new HttpResponseMessage
            {
                StatusCode = HttpStatusCode.OK,
                Content = new StringContent(responseXml, Encoding.UTF8, "text/xml")
            });

        var routerData = CreateTestRouterData(175.25m, "TRY", "ORDER555");

        // Act
        var result = await _connector.ProcessCaptureAsync(routerData);

        // Assert
        Assert.NotNull(result.Response);
        Assert.True(result.Response.Success);
        Assert.Equal("HLK123456", result.Response.ConnectorCaptureId);
        Assert.Equal(175.25m, result.Response.CapturedAmount);
    }

    [Fact]
    public async Task ProcessCaptureAsync_InsufficientFunds_ReturnsError()
    {
        // Arrange
        var responseXml = @"<?xml version=""1.0"" encoding=""utf-8""?>
            <soapenv:Envelope>
              <soapenv:Body>
                <PostAuthResponse>
                  <Response>Declined</Response>
                  <ErrorMessage>InsufficientFunds: Kart bakiyesi yetersiz</ErrorMessage>
                </PostAuthResponse>
              </soapenv:Body>
            </soapenv:Envelope>";

        _mockHttpMessageHandler.Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(new HttpResponseMessage
            {
                StatusCode = HttpStatusCode.OK,
                Content = new StringContent(responseXml, Encoding.UTF8, "text/xml")
            });

        var routerData = CreateTestRouterData(1000.00m, "TRY", "ORDER666");

        // Act
        var result = await _connector.ProcessCaptureAsync(routerData);

        // Assert
        Assert.NotNull(result.Response);
        Assert.False(result.Response.Success);
        Assert.NotNull(result.Response.Error);
        Assert.Equal("INSUFFICIENT_FUNDS", result.Response.Error.Code);
        Assert.Contains("bakiyesi", result.Response.Error.Message ?? "", StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task ProcessCaptureAsync_GenericError_ReturnsUnknownError()
    {
        // Arrange
        var responseXml = @"<?xml version=""1.0"" encoding=""utf-8""?>
            <soapenv:Envelope>
              <soapenv:Body>
                <PostAuthResponse>
                  <Response>Error</Response>
                  <ErrorMessage>System unavailable</ErrorMessage>
                </PostAuthResponse>
              </soapenv:Body>
            </soapenv:Envelope>";

        _mockHttpMessageHandler.Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(new HttpResponseMessage
            {
                StatusCode = HttpStatusCode.OK,
                Content = new StringContent(responseXml, Encoding.UTF8, "text/xml")
            });

        var routerData = CreateTestRouterData(200.00m, "TRY", "ORDER777");

        // Act
        var result = await _connector.ProcessCaptureAsync(routerData);

        // Assert
        Assert.NotNull(result.Response);
        Assert.False(result.Response.Success);
        Assert.NotNull(result.Response.Error);
        Assert.Equal("UNKNOWN_ERROR", result.Response.Error.Code);
    }

    private PaymentRouterData<CaptureRequest, CaptureResponse> CreateTestRouterData(
        decimal amount,
        string currency,
        string providerTransactionId)
    {
        var connectorConfig = new Domain.Entities.ConnectorConfiguration(
            configurationId: Guid.NewGuid(),
            connectorId: 1,
            name: "Halkbank Test",
            mode: "test",
            baseUrl: "https://test.halkbank.com/api",
            clientId: new Domain.ValueObjects.SecretValue("TEST_HALK_MID"),
            clientSecret: new Domain.ValueObjects.SecretValue("TEST_HALK_TID"),
            apiKey: null,
            storeKey: null,
            extraCredentials: null,
            isActive: true);

        var captureRequest = new CaptureRequest
        {
            ProviderTransactionId = providerTransactionId,
            Amount = amount,
            Currency = currency,
            Reason = "Test capture"
        };

        return PaymentRouterData<CaptureRequest, CaptureResponse>.Create(
            flowId: Guid.NewGuid().ToString(),
            merchantId: Guid.NewGuid().ToString(),
            config: connectorConfig,
            request: captureRequest,
            authType: new ConnectorAuthType.NoAuth()
        );
    }
}
