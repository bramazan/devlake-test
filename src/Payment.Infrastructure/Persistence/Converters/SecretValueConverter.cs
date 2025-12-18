using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Payment.Application.Interfaces;
using Payment.Domain.ValueObjects;

namespace Payment.Infrastructure.Persistence.Converters;

public class SecretValueConverter : ValueConverter<SecretValue, string>
{
    public SecretValueConverter(IEncryptionService encryptionService)
        : base(
            // To Provider (Write to DB): Encrypt the inner value
            secret => secret != null ? encryptionService.Encrypt(secret.Expose()) : null,
            // From Provider (Read from DB): Decrypt and wrap in SecretValue
            value => value != null ? new SecretValue(encryptionService.Decrypt(value)) : null)
    {
    }
}
