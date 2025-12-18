using System.Net;
using System.Text;
using Moq;
using Moq.Protected;
using Xunit;
using Payment.Domain.Models;
using Payment.Infrastructure.Connectors.Anadolubank;

namespace Payment.Infrastructure.Tests.Connectors.Anadolubank;

public class AnadolubankConnectorTests
{
    private readonly Mock<HttpMessageHandler> _mockHttpMessageHandler;
    private readonly HttpClient _httpClient;
    private readonly AnadolubankTransformer _transformer;
    private readonly AnadolubankConnector _connector;

    public AnadolubankConnectorTests()
    {
        _mockHttpMessageHandler = new Mock<HttpMessageHandler>();
        _httpClient = new HttpClient(_mockHttpMessageHandler.Object);
        _transformer = new AnadolubankTransformer();
        _connector = new AnadolubankConnector(_httpClient, _transformer);
    }

    [Fact]
    public async Task ProcessCaptureAsync_Success_ReturnsValidResponse()
    {
        // Arrange
        var responseXml = @"<?xml version=""1.0"" encoding=""utf-8""?>
            <AnadolubankResponse>
                <ResponseCode>0000</ResponseCode>
                <TransactionId>ADB123456789</TransactionId>
                <ErrorMessage></ErrorMessage>
            </AnadolubankResponse>";

        _mockHttpMessageHandler.Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(new HttpResponseMessage
            {
                StatusCode = HttpStatusCode.OK,
                Content = new StringContent(responseXml, Encoding.UTF8, "application/xml")
            });

        var routerData = CreateTestRouterData(350.25m, "TRY", "ORDER111");

        // Act
        var result = await _connector.ProcessCaptureAsync(routerData);

        // Assert
        Assert.NotNull(result.Response);
        Assert.True(result.Response.Success);
        Assert.Equal("ADB123456789", result.Response.ConnectorCaptureId);
        Assert.Equal(350.25m, result.Response.CapturedAmount);
    }

    [Fact]
    public async Task ProcessCaptureAsync_InsufficientFunds_ReturnsError()
    {
        // Arrange
        var responseXml = @"<?xml version=""1.0"" encoding=""utf-8""?>
            <AnadolubankResponse>
                <ResponseCode>0051</ResponseCode>
                <TransactionId></TransactionId>
                <ErrorMessage>Kart bakiyesi yetersiz</ErrorMessage>
            </AnadolubankResponse>";

        _mockHttpMessageHandler.Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(new HttpResponseMessage
            {
                StatusCode = HttpStatusCode.OK,
                Content = new StringContent(responseXml, Encoding.UTF8, "application/xml")
            });

        var routerData = CreateTestRouterData(850.00m, "TRY", "ORDER222");

        // Act
        var result = await _connector.ProcessCaptureAsync(routerData);

        // Assert
        Assert.NotNull(result.Response);
        Assert.False(result.Response.Success);
        Assert.NotNull(result.Response.Error);
        Assert.Equal("INSUFFICIENT_FUNDS", result.Response.Error.Code);
        Assert.Equal("0051", result.Response.Error.ConnectorCode);
    }

    [Fact]
    public async Task ProcessCaptureAsync_TransactionNotFound_ReturnsError()
    {
        // Arrange
        var responseXml = @"<?xml version=""1.0"" encoding=""utf-8""?>
            <AnadolubankResponse>
                <ResponseCode>0025</ResponseCode>
                <TransactionId></TransactionId>
                <ErrorMessage>Transaction not found</ErrorMessage>
            </AnadolubankResponse>";

        _mockHttpMessageHandler.Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(new HttpResponseMessage
            {
                StatusCode = HttpStatusCode.OK,
                Content = new StringContent(responseXml, Encoding.UTF8, "application/xml")
            });

        var routerData = CreateTestRouterData(100.00m, "TRY", "NOTFOUND999");

        // Act
        var result = await _connector.ProcessCaptureAsync(routerData);

        // Assert
        Assert.NotNull(result.Response);
        Assert.False(result.Response.Success);
        Assert.NotNull(result.Response.Error);
        Assert.Equal("TRANSACTION_NOT_FOUND", result.Response.Error.Code);
        Assert.Equal("0025", result.Response.Error.ConnectorCode);
    }

    [Fact]
    public async Task ProcessCaptureAsync_UnknownError_ReturnsUnknownError()
    {
        // Arrange
        var responseXml = @"<?xml version=""1.0"" encoding=""utf-8""?>
            <AnadolubankResponse>
                <ResponseCode>9999</ResponseCode>
                <TransactionId></TransactionId>
                <ErrorMessage>Genel sistem hatası</ErrorMessage>
            </AnadolubankResponse>";

        _mockHttpMessageHandler.Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(new HttpResponseMessage
            {
                StatusCode = HttpStatusCode.OK,
                Content = new StringContent(responseXml, Encoding.UTF8, "application/xml")
            });

        var routerData = CreateTestRouterData(250.00m, "TRY", "ORDER333");

        // Act
        var result = await _connector.ProcessCaptureAsync(routerData);

        // Assert
        Assert.NotNull(result.Response);
        Assert.False(result.Response.Success);
        Assert.NotNull(result.Response.Error);
        Assert.Equal("UNKNOWN_ERROR", result.Response.Error.Code);
        Assert.Equal("9999", result.Response.Error.ConnectorCode);
    }

    private PaymentRouterData<CaptureRequest, CaptureResponse> CreateTestRouterData(
        decimal amount,
        string currency,
        string providerTransactionId)
    {
        var connectorConfig = new Domain.Entities.ConnectorConfiguration(
            configurationId: Guid.NewGuid(),
            connectorId: 1,
            name: "Anadolubank Test",
            mode: "test",
            baseUrl: "https://test.anadolubank.com/api",
            clientId: new Domain.ValueObjects.SecretValue("TEST_ADB_CODE"),
            clientSecret: null,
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
