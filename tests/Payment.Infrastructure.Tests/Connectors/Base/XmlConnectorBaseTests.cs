using System.Net;
using System.Text;
using System.Xml.Serialization;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using Moq.Protected;
using Payment.Domain.Enums;
using Payment.Domain.Models;
using Payment.Infrastructure.Connectors.Base;
using Xunit;

namespace Payment.Infrastructure.Tests.Connectors.Base;

public class XmlConnectorBaseTests
{
    private readonly Mock<HttpMessageHandler> _mockHttpMessageHandler;
    private readonly HttpClient _httpClient;
    private readonly Mock<ILogger<TestXmlConnector>> _mockLogger;
    private readonly TestXmlConnector _connector;

    public XmlConnectorBaseTests()
    {
        _mockHttpMessageHandler = new Mock<HttpMessageHandler>();
        _httpClient = new HttpClient(_mockHttpMessageHandler.Object);
        _mockLogger = new Mock<ILogger<TestXmlConnector>>();
        _connector = new TestXmlConnector(_httpClient, _mockLogger.Object);
    }

    #region SerializeToXml Tests

    [Fact]
    public void SerializeToXml_ValidObject_ReturnsValidXml()
    {
        // Arrange
        var testObject = new TestXmlModel { Id = "123", Name = "Test" };

        // Act
        var result = _connector.TestSerializeToXml(testObject);

        // Assert
        result.Should().Contain("<Id>123</Id>");
        result.Should().Contain("<Name>Test</Name>");
    }

    [Fact]
    public void SerializeToXml_NoXmlDeclaration()
    {
        // Arrange
        var testObject = new TestXmlModel { Id = "1", Name = "Test" };

        // Act
        var result = _connector.TestSerializeToXml(testObject);

        // Assert
        result.Should().NotContain("<?xml");
    }

    [Fact]
    public void SerializeToXml_NoNamespaces()
    {
        // Arrange
        var testObject = new TestXmlModel { Id = "1", Name = "Test" };

        // Act
        var result = _connector.TestSerializeToXml(testObject);

        // Assert
        result.Should().NotContain("xmlns");
    }

    #endregion

    #region DeserializeFromXml Tests

    [Fact]
    public void DeserializeFromXml_ValidXml_ReturnsObject()
    {
        // Arrange
        var xml = "<TestXmlModel><Id>456</Id><Name>Deserialized</Name></TestXmlModel>";

        // Act
        var result = _connector.TestDeserializeFromXml<TestXmlModel>(xml);

        // Assert
        result.Should().NotBeNull();
        result!.Id.Should().Be("456");
        result.Name.Should().Be("Deserialized");
    }

    [Fact]
    public void DeserializeFromXml_EmptyXml_ReturnsNull()
    {
        // Arrange
        var xml = "";

        // Act
        var result = _connector.TestDeserializeFromXml<TestXmlModel>(xml);

        // Assert
        result.Should().BeNull();
    }

    [Fact]
    public void DeserializeFromXml_NullXml_ReturnsNull()
    {
        // Act
        var result = _connector.TestDeserializeFromXml<TestXmlModel>(null!);

        // Assert
        result.Should().BeNull();
    }

    #endregion

    #region GetEndpointUrl Tests

    [Fact]
    public void GetEndpointUrl_ConfiguredUrl_ReturnsConfiguredUrl()
    {
        // Arrange
        var configuredUrl = "https://configured-bank.com/api";
        var defaultUrl = "https://default-bank.com/api";

        // Act
        var result = _connector.TestGetEndpointUrl(configuredUrl, defaultUrl);

        // Assert
        result.Should().Be(configuredUrl);
    }

    [Fact]
    public void GetEndpointUrl_NullConfiguredUrl_ReturnsDefaultUrl()
    {
        // Arrange
        string? configuredUrl = null;
        var defaultUrl = "https://default-bank.com/api";

        // Act
        var result = _connector.TestGetEndpointUrl(configuredUrl, defaultUrl);

        // Assert
        result.Should().Be(defaultUrl);
    }

    [Fact]
    public void GetEndpointUrl_EmptyConfiguredUrl_ReturnsDefaultUrl()
    {
        // Arrange
        var configuredUrl = "";
        var defaultUrl = "https://default-bank.com/api";

        // Act
        var result = _connector.TestGetEndpointUrl(configuredUrl, defaultUrl);

        // Assert
        result.Should().Be(defaultUrl);
    }

    [Fact]
    public void GetEndpointUrl_WhitespaceConfiguredUrl_ReturnsDefaultUrl()
    {
        // Arrange
        var configuredUrl = "   ";
        var defaultUrl = "https://default-bank.com/api";

        // Act
        var result = _connector.TestGetEndpointUrl(configuredUrl, defaultUrl);

        // Assert
        result.Should().Be(defaultUrl);
    }

    #endregion

    #region SendXmlRequestAsync Tests

    [Fact]
    public async Task SendXmlRequestAsync_AddsTransactionIdHeader()
    {
        // Arrange
        var transactionId = Guid.NewGuid();
        var testRequest = new TestXmlModel { Id = "1", Name = "Test" };
        HttpRequestMessage? capturedRequest = null;

        _mockHttpMessageHandler
            .Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>())
            .Callback<HttpRequestMessage, CancellationToken>((req, _) => capturedRequest = req)
            .ReturnsAsync(new HttpResponseMessage
            {
                StatusCode = HttpStatusCode.OK,
                Content = new StringContent("<Response>OK</Response>")
            });

        // Act
        await _connector.TestSendXmlRequestAsync(testRequest, "https://test.com/api", transactionId);

        // Assert
        capturedRequest.Should().NotBeNull();
        capturedRequest!.Headers.Should().Contain(h => h.Key == "X-Transaction-Id");
        capturedRequest.Headers.GetValues("X-Transaction-Id").First().Should().Be(transactionId.ToString());
    }

    [Fact]
    public async Task SendXmlRequestAsync_WithoutTransactionId_NoHeader()
    {
        // Arrange
        var testRequest = new TestXmlModel { Id = "1", Name = "Test" };
        HttpRequestMessage? capturedRequest = null;

        _mockHttpMessageHandler
            .Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>())
            .Callback<HttpRequestMessage, CancellationToken>((req, _) => capturedRequest = req)
            .ReturnsAsync(new HttpResponseMessage
            {
                StatusCode = HttpStatusCode.OK,
                Content = new StringContent("<Response>OK</Response>")
            });

        // Act
        await _connector.TestSendXmlRequestAsync(testRequest, "https://test.com/api", null);

        // Assert
        capturedRequest.Should().NotBeNull();
        capturedRequest!.Headers.Should().NotContain(h => h.Key == "X-Transaction-Id");
    }

    [Fact]
    public async Task SendXmlRequestAsync_SendsXmlContent()
    {
        // Arrange
        var testRequest = new TestXmlModel { Id = "789", Name = "ContentTest" };
        string? capturedContent = null;

        _mockHttpMessageHandler
            .Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>())
            .Callback<HttpRequestMessage, CancellationToken>(async (req, _) => 
            {
                capturedContent = await req.Content!.ReadAsStringAsync();
            })
            .ReturnsAsync(new HttpResponseMessage
            {
                StatusCode = HttpStatusCode.OK,
                Content = new StringContent("<Response>OK</Response>")
            });

        // Act
        await _connector.TestSendXmlRequestAsync(testRequest, "https://test.com/api", null);

        // Assert
        capturedContent.Should().Contain("<Id>789</Id>");
        capturedContent.Should().Contain("<Name>ContentTest</Name>");
    }

    [Fact]
    public async Task SendXmlRequestAsync_ReturnsResponseContent()
    {
        // Arrange
        var testRequest = new TestXmlModel { Id = "1", Name = "Test" };
        var expectedResponse = "<TestResponse><Status>Success</Status></TestResponse>";

        _mockHttpMessageHandler
            .Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(new HttpResponseMessage
            {
                StatusCode = HttpStatusCode.OK,
                Content = new StringContent(expectedResponse)
            });

        // Act
        var result = await _connector.TestSendXmlRequestAsync(testRequest, "https://test.com/api", null);

        // Assert
        result.Should().Be(expectedResponse);
    }

    #endregion

    #region CheckHealthAsync Tests

    [Fact]
    public async Task CheckHealthAsync_ReturnsHealthy()
    {
        // Act
        var result = await _connector.CheckHealthAsync();

        // Assert
        result.IsHealthy.Should().BeTrue();
        result.ConnectorName.Should().Be("TestXmlConnector");
        result.Message.Should().Contain("healthy");
    }

    #endregion

    #region Test Helpers

    /// <summary>
    /// Concrete implementation of XmlConnectorBase for testing
    /// </summary>
    private class TestXmlConnector : XmlConnectorBase
    {
        public TestXmlConnector(HttpClient httpClient, ILogger logger) 
            : base(httpClient, logger)
        {
        }

        public override Guid ConnectorConfigId => Guid.Empty;
        public override string ConnectorName => "TestXmlConnector";
        public override ConnectorType ConnectorType => ConnectorType.Nestpay;
        public override IReadOnlyList<string> SupportedCurrencies => new[] { "TRY" };
        public override IReadOnlyList<string> SupportedCardBrands => new[] { "Visa" };
        public override IReadOnlyList<int> SupportedInstallments => new[] { 1 };
        public override int TimeoutSeconds => 30;
        public override int RetryCount => 3;
        public override bool IsActive => true;

        // Expose protected methods for testing
        public string TestSerializeToXml<T>(T obj) where T : class => SerializeToXml(obj);
        public T? TestDeserializeFromXml<T>(string xml) where T : class => DeserializeFromXml<T>(xml);
        public string TestGetEndpointUrl(string? configuredUrl, string defaultUrl) => GetEndpointUrl(configuredUrl, defaultUrl);
        public Task<string> TestSendXmlRequestAsync<TRequest>(TRequest request, string endpointUrl, Guid? transactionId) 
            where TRequest : class => SendXmlRequestAsync(request, endpointUrl, transactionId);
    }

    [XmlRoot("TestXmlModel")]
    public class TestXmlModel
    {
        public string Id { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
    }

    #endregion
}
