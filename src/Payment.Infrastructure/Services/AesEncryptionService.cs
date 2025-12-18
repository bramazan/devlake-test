using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Configuration;
using Payment.Application.Interfaces;

namespace Payment.Infrastructure.Services;

public class AesEncryptionService : IEncryptionService
{
    private readonly byte[] _key;

    public AesEncryptionService(IConfiguration configuration)
    {
        var keyBase64 = configuration["Encryption:Key"];
        if (string.IsNullOrEmpty(keyBase64))
        {
             // For dev/test if not set, we can throw or use a default (not recommended for prod)
             // Throwing ensures we don't accidentally run without a key
             throw new InvalidOperationException("Encryption:Key is missing in configuration.");
        }
        
        try 
        {
            _key = Convert.FromBase64String(keyBase64);
            if (_key.Length != 32)
            {
                throw new InvalidOperationException("Encryption:Key must be a 32-byte (256-bit) Base64 string.");
            }
        }
        catch (FormatException)
        {
             throw new InvalidOperationException("Encryption:Key is not a valid Base64 string.");
        }
    }

    // Constructor for testing with explicit key
    public AesEncryptionService(string base64Key)
    {
        _key = Convert.FromBase64String(base64Key);
    }

    public string Encrypt(string plainText)
    {
        if (string.IsNullOrEmpty(plainText)) return plainText;

        // AES-GCM requires: Key (32 bytes), Nonce (12 bytes), Tag (16 bytes)
        // Output format: Nonce (12) + Ciphertext (N) + Tag (16) -> Base64

        var plainBytes = Encoding.UTF8.GetBytes(plainText);
        var nonce = new byte[AesGcm.NonceByteSizes.MaxSize]; // 12 bytes
        RandomNumberGenerator.Fill(nonce);

        var cipherText = new byte[plainBytes.Length];
        var tag = new byte[AesGcm.TagByteSizes.MaxSize]; // 16 bytes

        using var aes = new AesGcm(_key, AesGcm.TagByteSizes.MaxSize);
        aes.Encrypt(nonce, plainBytes, cipherText, tag);

        // Combine: Nonce + Ciphertext + Tag
        var result = new byte[nonce.Length + cipherText.Length + tag.Length];
        Buffer.BlockCopy(nonce, 0, result, 0, nonce.Length);
        Buffer.BlockCopy(cipherText, 0, result, nonce.Length, cipherText.Length);
        Buffer.BlockCopy(tag, 0, result, nonce.Length + cipherText.Length, tag.Length);

        return Convert.ToBase64String(result);
    }

    public string Decrypt(string cipherTextBase64)
    {
        if (string.IsNullOrEmpty(cipherTextBase64)) return cipherTextBase64;

        byte[] combined;
        try 
        {
             combined = Convert.FromBase64String(cipherTextBase64);
        }
        catch
        {
            // If it's not base64, assume it's plaintext (migration scenario) or handle error
            // For security, we should fail, but for practicality during migration/mixed state:
            // return cipherTextBase64; 
            // Better to fail if strict. Let's fail.
            throw new CryptographicException("Invalid ciphertext format.");
        }

        if (combined.Length < 12 + 16) // Min length: Nonce + Tag (empty payload)
        {
             throw new CryptographicException("Ciphertext too short.");
        }

        var nonce = new byte[12];
        var tag = new byte[16];
        var cipherText = new byte[combined.Length - 12 - 16];

        Buffer.BlockCopy(combined, 0, nonce, 0, 12);
        Buffer.BlockCopy(combined, 12, cipherText, 0, cipherText.Length);
        Buffer.BlockCopy(combined, 12 + cipherText.Length, tag, 0, 16);

        var plainBytes = new byte[cipherText.Length];

        using var aes = new AesGcm(_key, AesGcm.TagByteSizes.MaxSize);
        try 
        {
            aes.Decrypt(nonce, cipherText, tag, plainBytes);
        }
        catch (CryptographicException)
        {
            throw new CryptographicException("Decryption failed. Data corrupted or wrong key.");
        }

        return Encoding.UTF8.GetString(plainBytes);
    }
}
