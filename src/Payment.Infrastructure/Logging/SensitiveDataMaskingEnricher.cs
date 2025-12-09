using System.Text.RegularExpressions;
using Serilog.Core;
using Serilog.Events;

namespace Payment.Infrastructure.Logging;

/// <summary>
/// Serilog enricher that masks sensitive data in log properties.
/// Implements PCI-DSS compliant masking for card numbers, CVV, PIN, and other sensitive data.
/// </summary>
public partial class SensitiveDataMaskingEnricher : ILogEventEnricher
{
    // Regex patterns for sensitive data detection
    private static readonly Regex CardNumberRegex = CreateCardNumberRegex();
    private static readonly Regex CvvRegex = CreateCvvRegex();
    private static readonly Regex PinRegex = CreatePinRegex();
    private static readonly Regex EmailRegex = CreateEmailRegex();
    private static readonly Regex IbanRegex = CreateIbanRegex();
    private static readonly Regex PhoneRegex = CreatePhoneRegex();

    // System property names that should NOT be masked (whitelist)
    private static readonly HashSet<string> SystemPropertyNames = new(StringComparer.OrdinalIgnoreCase)
    {
        "trace.id",
        "trace.span_id",
        "span_id",
        "SpanId",
        "parent_span_id",
        "ParentSpanId",
        "trace_id",
        "TraceId",
        "correlation_id",
        "CorrelationId",
        "request_id",
        "RequestId",
        "activity_id",
        "ActivityId",
        "operation_id",
        "OperationId"
    };

    // Property names that should be masked
    private static readonly HashSet<string> SensitivePropertyNames = new(StringComparer.OrdinalIgnoreCase)
    {
        "CardNumber",
        "PAN",
        "CreditCardNumber",
        "DebitCardNumber",
        "AccountNumber",
        "CVV",
        "CVV2",
        "CVC",
        "CVC2",
        "SecurityCode",
        "PIN",
        "Password",
        "Secret",
        "Token",
        "ApiKey",
        "AccessToken",
        "RefreshToken",
        "PrivateKey",
        "SecretKey",
        "IBAN",
        "BankAccountNumber"
    };

    /// <summary>
    /// Enriches the log event by masking sensitive data in properties.
    /// </summary>
    /// <param name="logEvent">The log event to enrich.</param>
    /// <param name="propertyFactory">The property factory.</param>
    public void Enrich(LogEvent logEvent, ILogEventPropertyFactory propertyFactory)
    {
        var propertiesToUpdate = new List<LogEventProperty>();

        foreach (var property in logEvent.Properties)
        {
            var maskedValue = MaskPropertyValue(property.Key, property.Value);
            if (maskedValue != property.Value)
            {
                propertiesToUpdate.Add(new LogEventProperty(property.Key, maskedValue));
            }
        }

        foreach (var property in propertiesToUpdate)
        {
            logEvent.AddOrUpdateProperty(property);
        }
    }

    /// <summary>
    /// Masks a property value based on property name and content.
    /// </summary>
    private LogEventPropertyValue MaskPropertyValue(string propertyName, LogEventPropertyValue propertyValue)
    {
        // Skip system properties - they should never be masked
        if (IsSystemProperty(propertyName))
        {
            return propertyValue;
        }

        return propertyValue switch
        {
            ScalarValue scalarValue => MaskScalarValue(propertyName, scalarValue),
            StructureValue structureValue => MaskStructureValue(structureValue),
            SequenceValue sequenceValue => MaskSequenceValue(propertyName, sequenceValue),
            DictionaryValue dictionaryValue => MaskDictionaryValue(dictionaryValue),
            _ => propertyValue
        };
    }

    /// <summary>
    /// Masks a scalar value.
    /// </summary>
    private ScalarValue MaskScalarValue(string propertyName, ScalarValue scalarValue)
    {
        if (scalarValue.Value is not string stringValue || string.IsNullOrEmpty(stringValue))
        {
            return scalarValue;
        }

        // Check if property name indicates sensitive data
        if (IsSensitivePropertyName(propertyName))
        {
            return new ScalarValue(MaskSensitiveValue(propertyName, stringValue));
        }

        // Check content for sensitive patterns
        var maskedValue = MaskSensitivePatterns(stringValue);
        if (maskedValue != stringValue)
        {
            return new ScalarValue(maskedValue);
        }

        return scalarValue;
    }

    /// <summary>
    /// Masks a structure value by recursively processing properties.
    /// </summary>
    private StructureValue MaskStructureValue(StructureValue structureValue)
    {
        var maskedProperties = structureValue.Properties
            .Select(p => new LogEventProperty(p.Name, MaskPropertyValue(p.Name, p.Value)))
            .ToList();

        return new StructureValue(maskedProperties, structureValue.TypeTag);
    }

    /// <summary>
    /// Masks a sequence value by recursively processing elements.
    /// </summary>
    private SequenceValue MaskSequenceValue(string propertyName, SequenceValue sequenceValue)
    {
        var maskedElements = sequenceValue.Elements
            .Select(e => MaskPropertyValue(propertyName, e))
            .ToList();

        return new SequenceValue(maskedElements);
    }

    /// <summary>
    /// Masks a dictionary value by recursively processing entries.
    /// </summary>
    private DictionaryValue MaskDictionaryValue(DictionaryValue dictionaryValue)
    {
        var maskedElements = dictionaryValue.Elements
            .Select(kvp =>
            {
                var key = kvp.Key.Value?.ToString() ?? string.Empty;
                return new KeyValuePair<ScalarValue, LogEventPropertyValue>(
                    kvp.Key,
                    MaskPropertyValue(key, kvp.Value));
            })
            .ToList();

        return new DictionaryValue(maskedElements);
    }

    /// <summary>
    /// Checks if a property name is a system property that should not be masked.
    /// </summary>
    private static bool IsSystemProperty(string propertyName)
    {
        return SystemPropertyNames.Contains(propertyName);
    }

    /// <summary>
    /// Checks if a property name indicates sensitive data.
    /// </summary>
    private static bool IsSensitivePropertyName(string propertyName)
    {
        return SensitivePropertyNames.Any(s =>
            propertyName.Contains(s, StringComparison.OrdinalIgnoreCase));
    }

    /// <summary>
    /// Masks a known sensitive value based on property name.
    /// </summary>
    private static string MaskSensitiveValue(string propertyName, string value)
    {
        var lowerName = propertyName.ToLowerInvariant();

        // CVV, PIN - full mask
        if (lowerName.Contains("cvv") || lowerName.Contains("cvc") ||
            lowerName.Contains("pin") || lowerName.Contains("security"))
        {
            return "***";
        }

        // Password, Secret, Token, Key - full mask
        if (lowerName.Contains("password") || lowerName.Contains("secret") ||
            lowerName.Contains("token") || lowerName.Contains("key"))
        {
            return "***MASKED***";
        }

        // Card number - show first 6 and last 4
        if (lowerName.Contains("card") || lowerName.Contains("pan") ||
            lowerName.Contains("account"))
        {
            return MaskCardNumber(value);
        }

        // IBAN - show country code and last 4
        if (lowerName.Contains("iban"))
        {
            return MaskIban(value);
        }

        // Email - partial mask
        if (lowerName.Contains("email"))
        {
            return MaskEmail(value);
        }

        // Default - full mask
        return "***MASKED***";
    }

    /// <summary>
    /// Masks sensitive patterns in content.
    /// </summary>
    private static string MaskSensitivePatterns(string value)
    {
        var result = value;

        // Mask card numbers (PCI-DSS: show first 6 and last 4 only)
        result = CardNumberRegex.Replace(result, match => MaskCardNumber(match.Value));

        // Mask CVV patterns
        result = CvvRegex.Replace(result, "CVV:***");

        // Mask PIN patterns
        result = PinRegex.Replace(result, "PIN:***");

        // Mask emails
        result = EmailRegex.Replace(result, match => MaskEmail(match.Value));

        // Mask IBANs
        result = IbanRegex.Replace(result, match => MaskIban(match.Value));

        return result;
    }

    /// <summary>
    /// Masks a card number showing first 6 and last 4 digits (PCI-DSS compliant).
    /// Example: 4111111111111111 -> 411111******1111
    /// </summary>
    public static string MaskCardNumber(string cardNumber)
    {
        // Remove non-digit characters
        var digits = new string(cardNumber.Where(char.IsDigit).ToArray());

        if (digits.Length < 13 || digits.Length > 19)
        {
            return "***INVALID_CARD***";
        }

        // Show first 6 (BIN) and last 4 digits
        var bin = digits[..6];
        var lastFour = digits[^4..];
        var maskedMiddle = new string('*', digits.Length - 10);

        return $"{bin}{maskedMiddle}{lastFour}";
    }

    /// <summary>
    /// Masks an email address partially.
    /// Example: john.doe@example.com -> j***e@e***e.com
    /// </summary>
    public static string MaskEmail(string email)
    {
        var atIndex = email.IndexOf('@');
        if (atIndex <= 0)
        {
            return "***@***.***";
        }

        var localPart = email[..atIndex];
        var domainPart = email[(atIndex + 1)..];

        var maskedLocal = localPart.Length <= 2
            ? new string('*', localPart.Length)
            : $"{localPart[0]}{new string('*', localPart.Length - 2)}{localPart[^1]}";

        var dotIndex = domainPart.LastIndexOf('.');
        if (dotIndex <= 0)
        {
            return $"{maskedLocal}@***";
        }

        var domainName = domainPart[..dotIndex];
        var tld = domainPart[(dotIndex + 1)..];

        var maskedDomain = domainName.Length <= 2
            ? new string('*', domainName.Length)
            : $"{domainName[0]}{new string('*', domainName.Length - 2)}{domainName[^1]}";

        return $"{maskedLocal}@{maskedDomain}.{tld}";
    }

    /// <summary>
    /// Masks an IBAN showing country code and last 4 characters.
    /// Example: TR330006100519786457841326 -> TR********************1326
    /// </summary>
    public static string MaskIban(string iban)
    {
        var cleanIban = iban.Replace(" ", "").ToUpperInvariant();

        if (cleanIban.Length < 15)
        {
            return "***INVALID_IBAN***";
        }

        var countryCode = cleanIban[..2];
        var lastFour = cleanIban[^4..];
        var maskedMiddle = new string('*', cleanIban.Length - 6);

        return $"{countryCode}{maskedMiddle}{lastFour}";
    }

    /// <summary>
    /// Masks a phone number showing last 4 digits.
    /// Example: +905551234567 -> +90*******4567
    /// </summary>
    public static string MaskPhone(string phone)
    {
        var digits = new string(phone.Where(c => char.IsDigit(c) || c == '+').ToArray());

        if (digits.Length < 10)
        {
            return "***";
        }

        var prefix = digits.StartsWith('+') ? digits[..3] : "";
        var lastFour = digits[^4..];
        var maskedMiddle = new string('*', digits.Length - prefix.Length - 4);

        return $"{prefix}{maskedMiddle}{lastFour}";
    }

    #region Regex Generation

    // Card number pattern: starts with 3,4,5,6 (valid card prefixes) followed by 12-18 more digits
    // This is more specific than the previous pattern to avoid matching span IDs and other numeric strings
    [GeneratedRegex(@"\b[3-6]\d{12,18}\b", RegexOptions.Compiled)]
    private static partial Regex CreateCardNumberRegex();

    [GeneratedRegex(@"\b(?:CVV|CVC|CVV2|CVC2)[:\s]*\d{3,4}\b", RegexOptions.IgnoreCase | RegexOptions.Compiled)]
    private static partial Regex CreateCvvRegex();

    [GeneratedRegex(@"\bPIN[:\s]*\d{4,6}\b", RegexOptions.IgnoreCase | RegexOptions.Compiled)]
    private static partial Regex CreatePinRegex();

    [GeneratedRegex(@"\b[A-Za-z0-9._%+-]+@[A-Za-z0-9.-]+\.[A-Z|a-z]{2,}\b", RegexOptions.Compiled)]
    private static partial Regex CreateEmailRegex();

    [GeneratedRegex(@"\b[A-Z]{2}\d{2}[A-Z0-9]{4,30}\b", RegexOptions.Compiled)]
    private static partial Regex CreateIbanRegex();

    [GeneratedRegex(@"\+?\d[\d\s-]{9,14}\d", RegexOptions.Compiled)]
    private static partial Regex CreatePhoneRegex();

    #endregion
}