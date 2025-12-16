using System.Text.Json.Serialization;

namespace Payment.Contract.Common;

public record PaymentErrorResponse(
    [property: JsonPropertyName("type")] string Type,
    [property: JsonPropertyName("code")] string Code,
    [property: JsonPropertyName("title")] string Title,
    [property: JsonPropertyName("status")] int Status,
    [property: JsonPropertyName("detail")] string Detail,
    [property: JsonPropertyName("instance")] string Instance,
    [property: JsonPropertyName("traceId")] string TraceId,
    [property: JsonPropertyName("errors")] IEnumerable<PaymentFieldError>? Errors = null
);

public record PaymentFieldError(
    [property: JsonPropertyName("field")] string Field,
    [property: JsonPropertyName("message")] string Message
);
