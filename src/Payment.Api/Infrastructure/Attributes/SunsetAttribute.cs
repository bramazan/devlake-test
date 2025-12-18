namespace Payment.Api.Infrastructure.Attributes;

/// <summary>
/// Specifies the sunset date for a deprecated API endpoint.
/// The sunset date indicates when the endpoint will be removed or stop functioning.
/// </summary>
/// <remarks>
/// This attribute should be used in conjunction with [ApiVersion(Deprecated = true)].
/// The date will be included in the Sunset HTTP header as per RFC 8594.
/// </remarks>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = false)]
public class SunsetAttribute : Attribute
{
    /// <summary>
    /// Gets the sunset date when the endpoint will be removed.
    /// </summary>
    public DateTime SunsetDate { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="SunsetAttribute"/> class.
    /// </summary>
    /// <param name="sunsetDate">The sunset date in ISO 8601 format (e.g., "2026-06-18").</param>
    /// <exception cref="ArgumentException">Thrown when the date format is invalid.</exception>
    public SunsetAttribute(string sunsetDate)
    {
        if (string.IsNullOrWhiteSpace(sunsetDate))
        {
            throw new ArgumentException("Sunset date cannot be null or empty.", nameof(sunsetDate));
        }

        if (!DateTime.TryParse(sunsetDate, out var date))
        {
            throw new ArgumentException(
                $"Invalid sunset date format: '{sunsetDate}'. Expected ISO 8601 format (e.g., '2026-06-18').",
                nameof(sunsetDate));
        }

        SunsetDate = date;
    }
}
