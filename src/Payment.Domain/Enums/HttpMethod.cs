namespace Payment.Domain.Enums;

/// <summary>
/// HTTP methods for API logging.
/// Named ApiHttpMethod to avoid collision with System.Net.Http.HttpMethod.
/// </summary>
public enum ApiHttpMethod
{
    GET,
    POST,
    PUT,
    DELETE
}
