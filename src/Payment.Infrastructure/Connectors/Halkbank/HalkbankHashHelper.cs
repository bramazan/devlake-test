using System.Security.Cryptography;
using System.Text;

namespace Payment.Infrastructure.Connectors.Halkbank;

/// <summary>
/// Hash helper for Halkbank 3D Secure integration (Asseco NestPay based)
/// </summary>
public static class HalkbankHashHelper
{
    /// <summary>
    /// Calculate SHA512 hash for 3D Secure form (same algorithm as NestPay)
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
        // Concatenate parameters (order matters)
        // clientid + oid + amount + okUrl + failUrl + trantype + installment + rnd + storeKey
        var plainText = $"{clientId}{oid}{amount}{okUrl}{failUrl}{tranType}{installment}{rnd}{storeKey}";
        
        using var sha512 = SHA512.Create();
        var inputBytes = Encoding.UTF8.GetBytes(plainText);
        var hashBytes = sha512.ComputeHash(inputBytes);
        
        return Convert.ToBase64String(hashBytes);
    }
}
