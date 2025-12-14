using Payment.Domain.ValueObjects;

namespace Payment.Domain.Models;

public abstract record ConnectorAuthType
{
    public sealed record HeaderKey(SecretValue ApiKey) : ConnectorAuthType;
    public sealed record BodyKey(SecretValue ApiKey, SecretValue KeyId) : ConnectorAuthType;
    public sealed record SignatureKey(SecretValue ApiKey, SecretValue SecretKey) : ConnectorAuthType;
    public sealed record MultiAuthKey(SecretValue ApiKey, SecretValue KeyId, SecretValue ApiSecret) : ConnectorAuthType;
    public sealed record OAuth2(string TokenUrl, SecretValue ClientId, SecretValue ClientSecret, string Scope) : ConnectorAuthType;
    public sealed record HashBased(SecretValue ProvisionPassword, string TerminalId, string MerchantId) : ConnectorAuthType;
    public sealed record NoAuth : ConnectorAuthType;
}
