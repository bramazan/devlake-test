using System.Net;
using System.Text;
using Moq;
using Moq.Protected;
using Xunit;
using Payment.Domain.Models;
using Payment.Infrastructure.Connectors.Vakifbank;

namespace Payment.Infrastructure.Tests.Connectors.Vakifbank;

public class VakifbankConnectorTests
{
    private readonly Mock<HttpMessageHandler> _mockHttpMessageHandler;
    private readonly HttpClient _httpClient;
    private readonly VakifbankTransformer _transformer;
    private readonly VakifbankConnector _connector;

    public VakifbankConnectorTests()
    {
        _mockHttpMessageHandler = new Mock<HttpMessageHandler>();
        _httpClient = new HttpClient(_mockHttpMessageHandler.Object);
        _transformer = new VakifbankTransformer();
        _connector = new VakifbankConnector(_httpClient, _transformer);
    }

    [Fact]
    public async Task ProcessCaptureAsync_Success_ReturnsValidResponse()
    {
        // Arrange
        var responseXml = @"<?xml version=""1.0"" encoding=""utf-8""?>
            <VposResponse>
                <ResultCode>00</ResultCode>
                <ResultMessage>Success</ResultMessage>
                <HostRefNum>VKF456789</HostRefNum>
            </VposResponse>";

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

        var routerData = CreateTestRouterData(425.75m, "TRY", "ORDER888");

        // Act
        var result = await _connector.ProcessCaptureAsync(routerData);

        // Assert
        Assert.NotNull(result.Response);
        Assert.True(result.Response.Success);
        Assert.Equal("VKF456789", result.Response.ConnectorCaptureId);
        Assert.Equal(425.75m, result.Response.CapturedAmount);
    }

    [Fact]
    public async Task ProcessCaptureAsync_InsufficientFunds_ReturnsError()
    {
        // Arrange
        var responseXml = @"<?xml version=""1.0"" encoding=""utf-8""?>
            <VposResponse>
                <ResultCode>51</ResultCode>
                <ResultMessage>Yetersiz bakiye</ResultMessage>
            </VposResponse>";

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

        var routerData = CreateTestRouterData(750.00m, "TRY", "ORDER444");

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
    public async Task ProcessCaptureAsync_InvalidTransaction_ReturnsError()
    {
        // Arrange
        var responseXml = @"<?xml version=""1.0"" encoding=""utf-8""?>
            <VposResponse>
                <ResultCode>12</ResultCode>
                <ResultMessage>Invalid transaction</ResultMessage>
            </VposResponse>";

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

        var routerData = CreateTestRouterData(100.00m, "TRY", "INVALID123");

        // Act
        var result = await _connector.ProcessCaptureAsync(routerData);

        // Assert
        Assert.NotNull(result.Response);
        Assert.False(result.Response.Success);
        Assert.NotNull(result.Response.Error);
        Assert.Equal("INVALID_TRANSACTION", result.Response.Error.Code);
        Assert.Equal("12", result.Response.Error.ConnectorCode);
    }

    private PaymentRouterData<CaptureRequest, CaptureResponse> CreateTestRouterData(
        decimal amount,
        string currency,
        string providerTransactionId)
    {
        var connectorConfig = new Domain.Entities.ConnectorConfiguration(
            configurationId: Guid.NewGuid(),
            connectorId: 1,
            name: "Vakifbank Test",
            mode: "test",
            baseUrl: "https://test.vakifbank.com/api",
            clientId: new Domain.ValueObjects.SecretValue("TEST_VKF_MBRID"),
            clientSecret: new Domain.ValueObjects.SecretValue("TEST_VKF_MID"),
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
