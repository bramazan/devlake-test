using System.Security.Cryptography;
using System.Text;

namespace Payment.Infrastructure.Connectors.Nestpay;

public static class NestPayHashHelper
{
    /// <summary>
    /// Calculates hash using SHA1 method (Hash v1/v2) - This is the default for Halkbank test environment
    /// Formula: Base64(SHA1(clientId + oid + amount + okUrl + failUrl + tranType + installment + rnd + storeKey))
    /// </summary>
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
        // Concatenate parameters without separator (v1/v2 format)
        // clientid + oid + amount + okUrl + failUrl + trantype + installment + rnd + storeKey
        var plainText = $"{clientId}{oid}{amount}{okUrl}{failUrl}{tranType}{installment}{rnd}{storeKey}";
        
        using var sha1 = SHA1.Create();
        var inputBytes = Encoding.UTF8.GetBytes(plainText);
        var hashBytes = sha1.ComputeHash(inputBytes);
        
        return Convert.ToBase64String(hashBytes);
    }

    /// <summary>
    /// Calculates hash using Hash v3 method (SHA512 with pipe-separated and escaped parameters)
    /// Use this when bank requires hashAlgorithm=ver3
    /// </summary>
    public static string CalculateHashV3(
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
        // Hash v3: Parameters are pipe-separated and escaped
        // Order: clientId|oid|amount|okUrl|failUrl|tranType|installment|rnd|storeKey
        var escapedParams = new[]
        {
            EscapeValue(clientId),
            EscapeValue(oid),
            EscapeValue(amount),
            EscapeValue(okUrl),
            EscapeValue(failUrl),
            EscapeValue(tranType),
            EscapeValue(installment),
            EscapeValue(rnd),
            EscapeValue(storeKey)
        };
        
        var plainText = string.Join("|", escapedParams);
        
        using var sha512 = SHA512.Create();
        var inputBytes = Encoding.UTF8.GetBytes(plainText);
        var hashBytes = sha512.ComputeHash(inputBytes);
        
        return Convert.ToBase64String(hashBytes);
    }

    /// <summary>
    /// Escapes special characters for Hash v3 calculation
    /// Backslash (\) and pipe (|) characters must be escaped
    /// </summary>
    private static string EscapeValue(string value)
    {
        if (string.IsNullOrEmpty(value))
            return value;
        
        // First escape backslashes, then escape pipes
        return value
            .Replace("\\", "\\\\")
            .Replace("|", "\\|");
    }
}

