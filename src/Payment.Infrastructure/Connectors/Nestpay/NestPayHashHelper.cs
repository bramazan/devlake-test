using System.Security.Cryptography;
using System.Text;

namespace Payment.Infrastructure.Connectors.Nestpay;

public static class NestPayHashHelper
{
    /// <summary>
    /// Calculates hash using SHA1 method (Hash v1) - OBSOLETE, do not use for new integrations
    /// Formula: Base64(SHA1(clientId + oid + amount + okUrl + failUrl + tranType + installment + rnd + storeKey))
    /// </summary>
    [Obsolete("Hash v1 is deprecated. Use CalculateHashV3 instead.")]
    public static string CalculateHash(
        string clientId,
        string oid,
        string amount,
        string okUrl,
        string failUrl,
        string tranType,
        string installment,
        string rnd,
        string storeKey)
    {
        // Concatenate parameters without separator (v1 format)
        var plainText = $"{clientId}{oid}{amount}{okUrl}{failUrl}{tranType}{installment}{rnd}{storeKey}";
        
        using var sha1 = SHA1.Create();
        var inputBytes = Encoding.UTF8.GetBytes(plainText);
        var hashBytes = sha1.ComputeHash(inputBytes);
        
        return Convert.ToBase64String(hashBytes);
    }

    /// <summary>
    /// Calculates hash using Hash v3 method.
    /// According to Nestpay Hash v3 documentation:
    /// - ALL parameters sent to Nestpay are included (except 'encoding', 'hash', 'hashAlgorithm')
    /// - Parameters are sorted ALPHABETICALLY by key (case-insensitive)
    /// - Pipe (|) is used as separator
    /// - storeKey is appended at the END
    /// - SHA512 + Base64
    /// </summary>
    public static string CalculateHashV3(
        Dictionary<string, string> parameters,
        string storeKey)
    {
        var plainText = BuildHashPlainText(parameters, storeKey);
        
        using var sha512 = SHA512.Create();
        var inputBytes = Encoding.UTF8.GetBytes(plainText);
        var hashBytes = sha512.ComputeHash(inputBytes);
        
        return Convert.ToBase64String(hashBytes);
    }

    /// <summary>
    /// Same as CalculateHashV3 but also returns the plaintext for logging/debugging
    /// </summary>
    public static (string Hash, string PlainText) CalculateHashV3WithPlainText(
        Dictionary<string, string> parameters,
        string storeKey)
    {
        var plainText = BuildHashPlainText(parameters, storeKey);
        
        using var sha512 = SHA512.Create();
        var inputBytes = Encoding.UTF8.GetBytes(plainText);
        var hashBytes = sha512.ComputeHash(inputBytes);
        
        return (Convert.ToBase64String(hashBytes), plainText);
    }

    /// <summary>
    /// Builds the plaintext string for Hash v3 calculation
    /// Per Hash v3 documentation:
    /// - ALL parameters sent to Nestpay are included (except 'encoding', 'hash')
    /// - Parameters are sorted ALPHABETICALLY by key (case-insensitive)
    /// - Pipe (|) is used as separator
    /// - If a parameter value is empty/null, still include empty value (results in ||)
    /// - storeKey is appended at the END
    /// </summary>
    private static string BuildHashPlainText(Dictionary<string, string> parameters, string storeKey)
    {
        // Per documentation: Only 'encoding' and 'hash' parameters should be excluded
        // Note: 'hashAlgorithm' IS included in hash calculation (see doc example)
        var filteredParams = parameters
            .Where(p => !p.Key.Equals("encoding", StringComparison.OrdinalIgnoreCase)
                     && !p.Key.Equals("hash", StringComparison.OrdinalIgnoreCase))
            .ToList();
        
        // 2. Sort alphabetically by key (case-insensitive) as per documentation
        var sortedParams = filteredParams
            .OrderBy(p => p.Key, StringComparer.OrdinalIgnoreCase)
            .ToList();
        
        // 3. Escape values and join with pipe separator
        // IMPORTANT: If value is null or empty, use empty string (results in || for missing params)
        var escapedValues = sortedParams
            .Select(p => EscapeValue(p.Value ?? string.Empty))
            .ToList();
        
        // 4. Add storeKey at the end
        escapedValues.Add(EscapeValue(storeKey));
        
        return string.Join("|", escapedValues);
    }

    /// <summary>
    /// Escapes special characters for Hash v3 calculation
    /// Backslash (\) and pipe (|) characters must be escaped
    /// </summary>
    private static string EscapeValue(string value)
    {
        if (string.IsNullOrEmpty(value))
            return value ?? string.Empty;
        
        // First escape backslashes, then escape pipes
        return value
            .Replace("\\", "\\\\")
            .Replace("|", "\\|");
    }
}
