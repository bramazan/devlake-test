namespace Payment.Domain.ValueObjects;

/// <summary>
/// Hassas veriler için güvenli wrapper. Logging ve debug'da maskelenmiş değer gösterir.
/// </summary>
public sealed class SecretValue
{
    public string Value { get; private set; } // EF Core için public yapıldı

    private SecretValue() { } // EF Core için

    public SecretValue(string value) => Value = value;

    /// <summary>
    /// Gerçek değeri açıkça istemek gerekir
    /// </summary>
    public string Expose() => Value;

    /// <summary>
    /// Logging ve debug için maskelenmiş değer
    /// </summary>
    public override string ToString() => "***REDACTED***";

    /// <summary>
    /// Kısa maskelenmiş gösterim
    /// </summary>
    public string ToMaskedString() => Value?.Length > 4
        ? $"{Value[..2]}***{Value[^2..]}"
        : "****";
}