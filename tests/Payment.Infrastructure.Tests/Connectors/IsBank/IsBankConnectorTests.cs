using System.Net;
using System.Text;
using Moq;
using Moq.Protected;
using Xunit;
using Payment.Domain.Models;
using Payment.Infrastructure.Connectors.IsBank;

namespace Payment.Infrastructure.Tests.Connectors.IsBank;

public class IsBankConnectorTests
{
    private readonly Mock<HttpMessageHandler> _mockHttpMessageHandler;
    private readonly HttpClient _httpClient;
    private readonly IsBankTransformer _transformer;
    private readonly IsBankConnector _connector;

    public IsBankConnectorTests()
    {
        _mockHttpMessageHandler = new Mock<HttpMessageHandler>();
        _httpClient = new HttpClient(_mockHttpMessageHandler.Object);
        _transformer = new IsBankTransformer();
        _connector = new IsBankConnector(_httpClient, _transformer);
    }

    [Fact]
    public async Task ProcessCaptureAsync_Success_ReturnsValidResponse()
    {
        // Arrange
        var responseXml = @"<?xml version=""1.0"" encoding=""utf-8""?>
            <CC5Response>
                <Response>Approved</Response>
                <ProcReturnCode>00</ProcReturnCode>
                <TransId>ISB789012</TransId>
                <ErrMsg></ErrMsg>
            </CC5Response>";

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

        var routerData = CreateTestRouterData(320.00m, "TRY", "ORDER321");

        // Act
        var result = await _connector.ProcessCaptureAsync(routerData);

        // Assert
        Assert.NotNull(result.Response);
        Assert.True(result.Response.Success);
        Assert.Equal("ISB789012", result.Response.ConnectorCaptureId);
        Assert.Equal(320.00m, result.Response.CapturedAmount);
    }

    [Fact]
    public async Task ProcessCaptureAsync_InsufficientFunds_ReturnsError()
    {
        // Arrange
        var responseXml = @"<?xml version=""1.0"" encoding=""utf-8""?>
            <CC5Response>
                <Response>Declined</Response>
                <ProcReturnCode>51</ProcReturnCode>
                <TransId></TransId>
                <ErrMsg>Yetersiz bakiye</ErrMsg>
            </CC5Response>";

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

        var routerData = CreateTestRouterData(500.00m, "TRY", "ORDER654");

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
    public async Task ProcessCaptureAsync_TransactionNotFound_ReturnsError()
    {
        // Arrange
        var responseXml = @"<?xml version=""1.0"" encoding=""utf-8""?>
            <CC5Response>
                <Response>Declined</Response>
                <ProcReturnCode>25</ProcReturnCode>
                <TransId></TransId>
                <ErrMsg>Transaction not found</ErrMsg>
            </CC5Response>";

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

        var routerData = CreateTestRouterData(100.00m, "TRY", "INVALID_TRANS");

        // Act
        var result = await _connector.ProcessCaptureAsync(routerData);

        // Assert
        Assert.NotNull(result.Response);
        Assert.False(result.Response.Success);
        Assert.NotNull(result.Response.Error);
        Assert.Equal("TRANSACTION_NOT_FOUND", result.Response.Error.Code);
        Assert.Equal("25", result.Response.Error.ConnectorCode);
    }

    [Theory]
    [InlineData("TRY", "949")]
    [InlineData("USD", "840")]
    [InlineData("EUR", "978")]
    public async Task ProcessCaptureAsync_CurrencyConversion_SendsCorrectCode(string currency, string expectedCode)
    {
        // Arrange
        var responseXml = @"<?xml version=""1.0"" encoding=""utf-8""?>
            <CC5Response>
                <Response>Approved</Response>
                <ProcReturnCode>00</ProcReturnCode>
                <TransId>ISB123</TransId>
            </CC5Response>";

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
                Content = new StringContent(responseXml, Encoding.UTF8, "application/xml")
            });

        var routerData = CreateTestRouterData(100.00m, currency, "ORDER999");

        // Act
        await _connector.ProcessCaptureAsync(routerData);

        // Assert
        Assert.NotNull(capturedRequest);
        var requestContent = await capturedRequest.Content!.ReadAsStringAsync();
        Assert.Contains($"<Currency>{expectedCode}</Currency>", requestContent);
    }

    private PaymentRouterData<CaptureRequest, CaptureResponse> CreateTestRouterData(
        decimal amount,
        string currency,
        string providerTransactionId)
    {
        var connectorConfig = new Domain.Entities.ConnectorConfiguration(
            configurationId: Guid.NewGuid(),
            connectorId: 1,
            name: "IsBank Test",
            mode: "test",
            baseUrl: "https://test.isbank.com/api",
            clientId: new Domain.ValueObjects.SecretValue("TEST_CLIENT_ID"),
            clientSecret: new Domain.ValueObjects.SecretValue("TEST_PASSWORD"),
            apiKey: null,
            storeKey: new Domain.ValueObjects.SecretValue("TEST_STORE_KEY"),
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
