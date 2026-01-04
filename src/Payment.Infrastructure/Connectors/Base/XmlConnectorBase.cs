using System.Text;
using System.Xml;
using System.Xml.Serialization;
using Microsoft.Extensions.Logging;
using Payment.Domain.Enums;
using Payment.Domain.Interfaces;
using Payment.Domain.Models;

namespace Payment.Infrastructure.Connectors.Base;

/// <summary>
/// Abstract base class for XML-based bank connectors.
/// Provides common XML serialization, HTTP request handling, and health check functionality.
/// </summary>
public abstract class XmlConnectorBase : PaymentConnectorBase
{
    protected readonly HttpClient HttpClient;
    protected readonly ILogger Logger;
    protected readonly ICurrencyService CurrencyService;

    protected XmlConnectorBase(HttpClient httpClient, ILogger logger, ICurrencyService currencyService)
    {
        HttpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
        Logger = logger ?? throw new ArgumentNullException(nameof(logger));
        CurrencyService = currencyService ?? throw new ArgumentNullException(nameof(currencyService));
    }

    #region Currency Helpers

    /// <summary>
    /// Gets the numeric currency code for a given alpha code.
    /// Falls back to "949" (TRY) if currency is not found.
    /// </summary>
    /// <param name="alphaCode">Alpha currency code (e.g., "TRY", "USD")</param>
    /// <param name="defaultCode">Default numeric code if not found (default: "949" for TRY)</param>
    /// <returns>Numeric currency code</returns>
    protected string GetNumericCurrencyCode(string alphaCode, string defaultCode = "949")
    {
        return CurrencyService.GetNumericCode(alphaCode) ?? defaultCode;
    }

    #endregion

    #region XML Serialization

    /// <summary>
    /// Serializes an object to XML string without XML declaration and namespaces.
    /// </summary>
    /// <typeparam name="T">Type of object to serialize</typeparam>
    /// <param name="obj">Object to serialize</param>
    /// <returns>XML string representation</returns>
    protected string SerializeToXml<T>(T obj) where T : class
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

    /// <summary>
    /// Deserializes an XML string to an object.
    /// </summary>
    /// <typeparam name="T">Type of object to deserialize to</typeparam>
    /// <param name="xml">XML string to deserialize</param>
    /// <returns>Deserialized object or null if deserialization fails</returns>
    protected T? DeserializeFromXml<T>(string xml) where T : class
    {
        if (string.IsNullOrWhiteSpace(xml))
            return null;

        var serializer = new XmlSerializer(typeof(T));
        using var stringReader = new StringReader(xml);
        return serializer.Deserialize(stringReader) as T;
    }

    #endregion

    #region HTTP Helpers

    /// <summary>
    /// Gets the endpoint URL from configuration or returns the default.
    /// </summary>
    /// <param name="configuredUrl">URL from connector configuration</param>
    /// <param name="defaultUrl">Default URL to use if configured URL is empty</param>
    /// <returns>The endpoint URL to use</returns>
    protected string GetEndpointUrl(string? configuredUrl, string defaultUrl)
    {
        return string.IsNullOrWhiteSpace(configuredUrl) ? defaultUrl : configuredUrl;
    }

    /// <summary>
    /// Sends an XML request to the specified endpoint.
    /// </summary>
    /// <typeparam name="TRequest">Type of request object</typeparam>
    /// <param name="request">Request object to serialize and send</param>
    /// <param name="endpointUrl">Target endpoint URL</param>
    /// <param name="transactionId">Optional transaction ID for tracing</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>Response content as string</returns>
    protected async Task<string> SendXmlRequestAsync<TRequest>(
        TRequest request,
        string endpointUrl,
        Guid? transactionId = null,
        CancellationToken ct = default) where TRequest : class
    {
        var xmlContent = SerializeToXml(request);
        var content = new StringContent(xmlContent, Encoding.UTF8, "application/xml");

        using var httpRequest = new HttpRequestMessage(HttpMethod.Post, endpointUrl)
        {
            Content = content
        };

        if (transactionId.HasValue)
        {
            httpRequest.Headers.Add("X-Transaction-Id", transactionId.Value.ToString());
#if NET6_0_OR_GREATER
            httpRequest.Options.Set(Services.Monitoring.HttpLogContext.TransactionIdKey, transactionId.Value);
#endif
        }

        Logger.LogDebug("Sending XML request to {Endpoint} for transaction {TransactionId}", 
            endpointUrl, transactionId);

        var response = await HttpClient.SendAsync(httpRequest, ct);
        var responseContent = await response.Content.ReadAsStringAsync(ct);

        Logger.LogDebug("Received response from {Endpoint}: {StatusCode}", 
            endpointUrl, response.StatusCode);

        return responseContent;
    }

    /// <summary>
    /// Sends raw string content to the specified endpoint.
    /// </summary>
    /// <param name="content">Content to send</param>
    /// <param name="contentType">Content type (e.g., "text/xml", "application/xml")</param>
    /// <param name="endpointUrl">Target endpoint URL</param>
    /// <param name="transactionId">Optional transaction ID for tracing</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>Response content as string</returns>
    protected async Task<string> SendRawRequestAsync(
        string content,
        string contentType,
        string endpointUrl,
        Guid? transactionId = null,
        CancellationToken ct = default)
    {
        var httpContent = new StringContent(content, Encoding.UTF8, contentType);

        using var httpRequest = new HttpRequestMessage(HttpMethod.Post, endpointUrl)
        {
            Content = httpContent
        };

        if (transactionId.HasValue)
        {
            httpRequest.Headers.Add("X-Transaction-Id", transactionId.Value.ToString());
#if NET6_0_OR_GREATER
            httpRequest.Options.Set(Services.Monitoring.HttpLogContext.TransactionIdKey, transactionId.Value);
#endif
        }

        var response = await HttpClient.SendAsync(httpRequest, ct);
        return await response.Content.ReadAsStringAsync(ct);
    }

    #endregion

    #region XML Parsing Helpers

    /// <summary>
    /// Extracts a value from an XML string by tag name using regex.
    /// </summary>
    /// <param name="xml">XML string to parse</param>
    /// <param name="tagName">Name of the XML tag to extract</param>
    /// <returns>The value inside the tag, or null if not found</returns>
    protected static string? ExtractXmlValue(string xml, string tagName)
    {
        var pattern = $"<{tagName}>([^<]+)</{tagName}>";
        var match = System.Text.RegularExpressions.Regex.Match(xml, pattern);
        return match.Success ? match.Groups[1].Value : null;
    }

    #endregion

    #region Health Check

    /// <summary>
    /// Default health check implementation that returns healthy status.
    /// Override in derived classes to implement actual health checking logic.
    /// </summary>
    public override Task<HealthCheckResult> CheckHealthAsync(CancellationToken ct = default)
    {
        return Task.FromResult(new HealthCheckResult
        {
            IsHealthy = true,
            Message = $"{ConnectorName} connector is healthy",
            ConnectorName = ConnectorName,
            CheckedAt = DateTime.UtcNow
        });
    }

    #endregion
}
