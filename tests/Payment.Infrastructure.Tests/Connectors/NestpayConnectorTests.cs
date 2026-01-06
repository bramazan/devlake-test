using System.Net;
using System.Text;
using Microsoft.Extensions.Logging;
using Moq;
using Moq.Protected;
using Xunit;
using Payment.Domain.Interfaces;
using Payment.Domain.Models;
using Payment.Infrastructure.Connectors.Nestpay;
using Payment.Infrastructure.Connectors.Nestpay.Models;

namespace Payment.Infrastructure.Tests.Connectors;

public class NestpayConnectorTests
{
    private readonly Mock<HttpMessageHandler> _mockHttpMessageHandler;
    private readonly HttpClient _httpClient;
    private readonly NestpayTransformer _transformer;
    private readonly Mock<ICurrencyService> _mockCurrencyService;
    private readonly NestpayConnector _connector;

    public NestpayConnectorTests()
    {
        _mockHttpMessageHandler = new Mock<HttpMessageHandler>();
        _httpClient = new HttpClient(_mockHttpMessageHandler.Object);
        _transformer = new NestpayTransformer();
        
        _mockCurrencyService = new Mock<ICurrencyService>();
        _mockCurrencyService.Setup(x => x.GetNumericCode("TRY")).Returns("949");
        _mockCurrencyService.Setup(x => x.GetNumericCode("USD")).Returns("840");
        _mockCurrencyService.Setup(x => x.GetNumericCode("EUR")).Returns("978");
        
        _connector = new NestpayConnector(
            _httpClient, 
            _transformer, 
            Mock.Of<ILogger<NestpayConnector>>(),
            _mockCurrencyService.Object);
    }


    [Fact]
    public async Task ProcessCaptureAsync_Success_ReturnsValidResponse()
    {
        // Arrange
        var responseXml = @"<?xml version=""1.0"" encoding=""utf-8""?>
            <CC5Response>
                <Response>Approved</Response>
                <ProcReturnCode>00</ProcReturnCode>
                <TransId>123456789</TransId>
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

        var routerData = CreateTestRouterData(100.50m, "TRY", "ORDER123");

        // Act
        var result = await _connector.ProcessCaptureAsync(routerData);

        // Assert
        Assert.NotNull(result.Response);
        Assert.True(result.Response.Success);
        Assert.Equal("123456789", result.Response.ConnectorCaptureId);
        Assert.Equal(100.50m, result.Response.CapturedAmount);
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

        var routerData = CreateTestRouterData(100.00m, "TRY", "ORDER123");

        // Act
        var result = await _connector.ProcessCaptureAsync(routerData);

        // Assert
        Assert.NotNull(result.Response);
        Assert.False(result.Response.Success);
        Assert.NotNull(result.Response.Error);
        Assert.Equal("INSUFFICIENT_FUNDS", result.Response.Error.Code);
        Assert.Equal("51", result.Response.Error.ConnectorCode);
        Assert.Contains("bakiye", result.Response.Error.Message ?? "", StringComparison.OrdinalIgnoreCase);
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

        var routerData = CreateTestRouterData(100.00m, "TRY", "INVALID_ORDER");

        // Act
        var result = await _connector.ProcessCaptureAsync(routerData);

        // Assert
        Assert.NotNull(result.Response);
        Assert.False(result.Response.Success);
        Assert.NotNull(result.Response.Error);
        Assert.Equal("TRANSACTION_NOT_FOUND", result.Response.Error.Code);
        Assert.Equal("25", result.Response.Error.ConnectorCode);
    }

    [Fact]
    public async Task ProcessCaptureAsync_SystemError_ReturnsError()
    {
        // Arrange
        var responseXml = @"<?xml version=""1.0"" encoding=""utf-8""?>
            <CC5Response>
                <Response>Error</Response>
                <ProcReturnCode>96</ProcReturnCode>
                <TransId></TransId>
                <ErrMsg>System error</ErrMsg>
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

        var routerData = CreateTestRouterData(100.00m, "TRY", "ORDER123");

        // Act
        var result = await _connector.ProcessCaptureAsync(routerData);

        // Assert
        Assert.NotNull(result.Response);
        Assert.False(result.Response.Success);
        Assert.NotNull(result.Response.Error);
        Assert.Equal("SYSTEM_ERROR", result.Response.Error.Code);
        Assert.Equal("96", result.Response.Error.ConnectorCode);
    }

    [Theory]
    [InlineData("TRY", "949")]
    [InlineData("USD", "840")]
    [InlineData("EUR", "978")]
    public async Task ProcessCaptureAsync_CurrencyConversion_SendsCorrectCode(string currency, string expectedCurrencyCode)
    {
        // Arrange
        var responseXml = @"<?xml version=""1.0"" encoding=""utf-8""?>
            <CC5Response>
                <Response>Approved</Response>
                <ProcReturnCode>00</ProcReturnCode>
                <TransId>123456</TransId>
                <ErrMsg></ErrMsg>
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

        var routerData = CreateTestRouterData(100.00m, currency, "ORDER123");

        // Act
        await _connector.ProcessCaptureAsync(routerData);

        // Assert
        Assert.NotNull(capturedRequest);
        var requestContent = await capturedRequest.Content!.ReadAsStringAsync();
        Assert.Contains($"<Currency>{expectedCurrencyCode}</Currency>", requestContent);
    }

    private PaymentRouterData<CaptureRequest, CaptureResponse> CreateTestRouterData(
        decimal amount,
        string currency,
        string providerTransactionId)
    {
        var connectorConfig = new Domain.Entities.ConnectorConfiguration(
            connectorId: Guid.NewGuid(),
            name: "Nestpay Test",
            mode: Domain.Enums.ConnectorMode.Test,
            apiKey: null,
            secretKey: null,
            username: "TEST_USERNAME",
            password: "TEST_PASSWORD",
            terminalId: "TEST_TERMINAL",
            storeId: "TEST_STORE",
            apiEndpointUrl: "https://test.nestpay.com/api",
            threeDSecureEndpointUrl: null,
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

