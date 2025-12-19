using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Payment.Application.Interfaces;

namespace Payment.Infrastructure.Persistence.Converters;

/// <summary>
/// Converter for encrypting and decrypting string values in the database.
/// This converts string to string (plaintext to encrypted).
/// </summary>
public class EncryptedStringConverter : ValueConverter<string?, string?>
{
    public EncryptedStringConverter(IEncryptionService encryptionService)
        : base(
            // To Provider (Write to DB): Encrypt the value
            plainText => plainText != null ? encryptionService.Encrypt(plainText) : null,
            // From Provider (Read from DB): Decrypt the value
            cipherText => cipherText != null ? encryptionService.Decrypt(cipherText) : null)
    {
    }
}
