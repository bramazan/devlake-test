using System.Security.Cryptography;
using Microsoft.Extensions.Configuration;
using Moq;
using Payment.Infrastructure.Services;
using Xunit;

namespace Payment.Infrastructure.Tests.Services;

public class AesEncryptionServiceTests
{
    private readonly AesEncryptionService _service;
    private const string ValidKey = "12345678901234567890123456789012"; // 32 chars = 32 bytes (if we take bytes, but base64 is different)
    // 32 bytes valid base64:
    private const string ValidBase64Key = "AAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAA="; // 32 'A' is 0, padding. Wait. 32 bytes = 256 bits.
    // 32 bytes * 8 = 256. 256 / 6 = 42.6 chars. 44 chars with padding.
    // Let's generate a valid key.
    
    public AesEncryptionServiceTests()
    {
        // 32 bytes key
        var key = new byte[32];
        for (int i = 0; i < 32; i++) key[i] = (byte)i;
        var base64Key = Convert.ToBase64String(key);

        var configMock = new Mock<IConfiguration>();
        configMock.Setup(c => c["Encryption:Key"]).Returns(base64Key);

        _service = new AesEncryptionService(configMock.Object);
    }

    [Fact]
    public void Encrypt_ShouldReturnCipherText_WhenInputIsValid()
    {
        var plainText = "Hello World";
        var cipherText = _service.Encrypt(plainText);

        Assert.NotNull(cipherText);
        Assert.NotEqual(plainText, cipherText);
        Assert.True(cipherText.Length > plainText.Length); // Check padding/overhead
    }

    [Fact]
    public void Decrypt_ShouldReturnOriginalText_WhenInputIsEncrypted()
    {
        var plainText = "Sensitive Data 123";
        var cipherText = _service.Encrypt(plainText);
        var decrypted = _service.Decrypt(cipherText);

        Assert.Equal(plainText, decrypted);
    }

    [Fact]
    public void Decrypt_ShouldThrow_WhenKeyIsDifferent()
    {
        var plainText = "Test";
        var cipherText = _service.Encrypt(plainText);

        // Service with different key
        var key2 = new byte[32];
        key2[0] = 1; // Different
        var base64Key2 = Convert.ToBase64String(key2);
        
        var configMock2 = new Mock<IConfiguration>();
        configMock2.Setup(c => c["Encryption:Key"]).Returns(base64Key2);
        var service2 = new AesEncryptionService(configMock2.Object);

        Assert.Throws<CryptographicException>(() => service2.Decrypt(cipherText));
    }

    [Fact]
    public void Decrypt_ShouldThrow_WhenDataIsTampered()
    {
        var plainText = "Integrity Check";
        var cipherTextBase64 = _service.Encrypt(plainText);
        var cipherBytes = Convert.FromBase64String(cipherTextBase64);

        // Tamper with the last byte (Tag or Ciphertext)
        cipherBytes[^1] ^= 1;
        var tamperedText = Convert.ToBase64String(cipherBytes);

        Assert.Throws<CryptographicException>(() => _service.Decrypt(tamperedText));
    }

    [Fact]
    public void Encrypt_ShouldReturnNullOrEmpty_WhenInputIsNullOrEmpty()
    {
        Assert.Null(_service.Encrypt(null));
        Assert.Equal("", _service.Encrypt(""));
    }
}
