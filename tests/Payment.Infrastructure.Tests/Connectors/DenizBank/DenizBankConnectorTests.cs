using System.Net;
using System.Text;
using Moq;
using Moq.Protected;
using Xunit;
using Payment.Domain.Models;
using Payment.Infrastructure.Connectors.DenizBank;

namespace Payment.Infrastructure.Tests.Connectors.DenizBank;

public class DenizBankConnectorTests
{
    private readonly Mock<HttpMessageHandler> _mockHttpMessageHandler;
    private readonly HttpClient _httpClient;
    private readonly DenizBankTransformer _transformer;
    private readonly DenizBankConnector _connector;

    public DenizBankConnectorTests()
    {
        _mockHttpMessageHandler = new Mock<HttpMessageHandler>();
        _httpClient = new HttpClient(_mockHttpMessageHandler.Object);
        _transformer = new DenizBankTransformer();
        _connector = new DenizBankConnector(_httpClient, _transformer);
    }

    [Fact]
    public async Task ProcessCaptureAsync_Success_ReturnsValidResponse()
    {
        // Arrange
        var responseJson = @"{""ResultCode"":""00"",""ResultMessage"":""Success"",""TransId"":""DNZ987654""}";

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

        var routerData = CreateTestRouterData(250.50m, "TRY", "ORDER456");

        // Act
        var result = await _connector.ProcessCaptureAsync(routerData);

        // Assert
        Assert.NotNull(result.Response);
        Assert.True(result.Response.Success);
        Assert.Equal("DNZ987654", result.Response.ConnectorCaptureId);
        Assert.Equal(250.50m, result.Response.CapturedAmount);
    }

    [Fact]
    public async Task ProcessCaptureAsync_InsufficientFunds_ReturnsError()
    {
        // Arrange
        var responseJson = @"{""ResultCode"":""51"",""ResultMessage"":""Insufficient funds""}";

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

        var routerData = CreateTestRouterData(100.00m, "TRY", "ORDER789");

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
    public async Task ProcessCaptureAsync_DoNotHonor_ReturnsError()
    {
        // Arrange
        var responseJson = @"{""ResultCode"":""05"",""ResultMessage"":""Do not honor""}";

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

        var routerData = CreateTestRouterData(150.00m, "TRY", "ORDER999");

        // Act
        var result = await _connector.ProcessCaptureAsync(routerData);

        // Assert
        Assert.NotNull(result.Response);
        Assert.False(result.Response.Success);
        Assert.NotNull(result.Response.Error);
        Assert.Equal("DO_NOT_HONOR", result.Response.Error.Code);
    }

    [Theory]
    [InlineData("TRY", "949")]
    [InlineData("USD", "840")]
    [InlineData("EUR", "978")]
    public async Task ProcessCaptureAsync_CurrencyConversion_SendsCorrectCode(string currency, string expectedCode)
    {
        // Arrange
        var responseJson = @"{""ResultCode"":""00"",""TransId"":""DNZ123""}";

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
        Assert.Contains(expectedCode, requestContent);
    }

    private PaymentRouterData<CaptureRequest, CaptureResponse> CreateTestRouterData(
        decimal amount,
        string currency,
        string providerTransactionId)
    {
        var connectorConfig = new Domain.Entities.ConnectorConfiguration(
            configurationId: Guid.NewGuid(),
            connectorId: 1,
            name: "DenizBank Test",
            mode: "test",
            baseUrl: "https://test.denizbank.com/api",
            clientId: new Domain.ValueObjects.SecretValue("TEST_DENIZ_ID"),
            clientSecret: new Domain.ValueObjects.SecretValue("TEST_DENIZ_SECRET"),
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
