using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace Payment.Infrastructure.Persistence.Converters;

/// <summary>
/// Enum değerlerini SCREAMING_SNAKE_CASE formatına dönüştürür.
/// Örn: PartiallyRefunded → PARTIALLY_REFUNDED
/// </summary>
public class EnumToScreamingSnakeCaseConverter<TEnum> : ValueConverter<TEnum, string>
    where TEnum : struct, Enum
{
    public EnumToScreamingSnakeCaseConverter()
        : base(
            v => ToScreamingSnakeCase(v.ToString()),
            v => (TEnum)Enum.Parse(typeof(TEnum), FromScreamingSnakeCase(v), true))
    {
    }
    
    private static string ToScreamingSnakeCase(string value)
    {
        return string.Concat(
            value.Select((c, i) =>
                i > 0 && char.IsUpper(c) ? "_" + c : c.ToString()))
            .ToUpperInvariant();
    }
    
    private static string FromScreamingSnakeCase(string value)
    {
        return string.Join("",
            value.Split('_', StringSplitOptions.RemoveEmptyEntries)
                .Select(s => char.ToUpperInvariant(s[0]) + s.Substring(1).ToLowerInvariant()));
    }
}
