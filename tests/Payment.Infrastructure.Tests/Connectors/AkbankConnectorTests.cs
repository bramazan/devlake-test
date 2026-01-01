using System.Net;
using System.Text;
using Moq;
using Moq.Protected;
using Xunit;
using Payment.Domain.Models;
using Payment.Infrastructure.Connectors.Akbank;

namespace Payment.Infrastructure.Tests.Connectors;

public class AkbankConnectorTests
{
    private readonly Mock<HttpMessageHandler> _mockHttpMessageHandler;
    private readonly HttpClient _httpClient;
    private readonly AkbankTransformer _transformer;
    private readonly AkbankConnector _connector;

    public AkbankConnectorTests()
    {
        _mockHttpMessageHandler = new Mock<HttpMessageHandler>();
        _httpClient = new HttpClient(_mockHttpMessageHandler.Object);
        _transformer = new AkbankTransformer();
        _connector = new AkbankConnector(_httpClient, _transformer);
    }

    [Fact]
    public async Task ProcessCaptureAsync_Success_ReturnsValidResponse()
    {
        // Arrange
        var responseJson = "{\"approved\":\"1\",\"respCode\":\"00\",\"hostLogKey\":\"AKB123456\",\"respText\":\"Approved\"}";

        _mockHttpMessageHandler.Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(new HttpResponseMessage
            {
                StatusCode = HttpStatusCode.OK,
                Content = new StringContent(responseJson, Encoding.UTF8, "application/json")
            });

        var routerData = CreateTestRouterData(150.75m, "TRY", "ORDER123");

        // Act
        var result = await _connector.ProcessCaptureAsync(routerData);

        // Assert
        Assert.NotNull(result.Response);
        Assert.True(result.Response.Success);
        Assert.Equal("AKB123456", result.Response.ConnectorCaptureId);
        Assert.Equal(150.75m, result.Response.CapturedAmount);
    }

    [Fact]
    public async Task ProcessCaptureAsync_InsufficientFunds_ReturnsError()
    {
        // Arrange
        var responseJson = "{\"approved\":\"0\",\"respCode\":\"51\",\"respText\":\"Yetersiz bakiye\"}";

        _mockHttpMessageHandler.Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(new HttpResponseMessage
            {
                StatusCode = HttpStatusCode.OK,
                Content = new StringContent(responseJson, Encoding.UTF8, "application/json")
            });

        var routerData = CreateTestRouterData(100.00m, "TRY", "ORDER123");

        // Act
        var result = await _connector.ProcessCaptureAsync(routerData);

        // Assert
        Assert.NotNull(result.Response);
        Assert.False(result.Response.Success);
        Assert.NotNull(result.Response.Error);
        Assert.Equal("INSUFFICIENT_FUNDS", result.Response.Error.Code);
        Assert.Equal("51", result.Response.Error.ConnectorCode);
    }

    [Fact]
    public async Task ProcessCaptureAsync_SystemError_ReturnsError()
    {
        // Arrange
        var responseJson = "{\"approved\":\"0\",\"respCode\":\"99\",\"respText\":\"System error occurred\"}";

        _mockHttpMessageHandler.Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(new HttpResponseMessage
            {
                StatusCode = HttpStatusCode.OK,
                Content = new StringContent(responseJson, Encoding.UTF8, "application/json")
            });

        var routerData = CreateTestRouterData(200.00m, "TRY", "ORDER456");

        // Act
        var result = await _connector.ProcessCaptureAsync(routerData);

        // Assert
        Assert.NotNull(result.Response);
        Assert.False(result.Response.Success);
        Assert.NotNull(result.Response.Error);
        Assert.Equal("SYSTEM_ERROR", result.Response.Error.Code);
        Assert.Equal("99", result.Response.Error.ConnectorCode);
    }

    [Theory]
    [InlineData("TRY")]
    [InlineData("USD")]
    [InlineData("EUR")]
    public async Task ProcessCaptureAsync_DifferentCurrencies_SendsCorrectCurrency(string currency)
    {
        // Arrange
        var responseJson = "{\"approved\":\"1\",\"respCode\":\"00\",\"hostLogKey\":\"AKB123\"}";

        HttpRequestMessage? capturedRequest = null;
        _mockHttpMessageHandler.Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>())
            .Callback<HttpRequestMessage, CancellationToken>((req, ct) => capturedRequest = req)
            .ReturnsAsync(new HttpResponseMessage
            {
                StatusCode = HttpStatusCode.OK,
                Content = new StringContent(responseJson, Encoding.UTF8, "application/json")
            });

        var routerData = CreateTestRouterData(100.00m, currency, "ORDER123");

        // Act
        await _connector.ProcessCaptureAsync(routerData);

        // Assert
        Assert.NotNull(capturedRequest);
        var requestContent = await capturedRequest.Content!.ReadAsStringAsync();
        Assert.Contains($"currency={currency}", requestContent);
    }

    private PaymentRouterData<CaptureRequest, CaptureResponse> CreateTestRouterData(
        decimal amount,
        string currency,
        string providerTransactionId)
    {
        var connectorConfig = new Domain.Entities.ConnectorConfiguration(
            configurationId: Guid.NewGuid(),
            connectorId: 1,
            name: "Akbank Test",
            mode: "test",
            baseUrl: "https://test.akbank.com/api",
            clientId: new Domain.ValueObjects.SecretValue("TEST_MID"),
            clientSecret: new Domain.ValueObjects.SecretValue("TEST_TID"),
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
