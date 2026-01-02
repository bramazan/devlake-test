using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Payment.Domain.Entities;

namespace Payment.Infrastructure.Persistence.Configurations;

public class CurrencyConfiguration : IEntityTypeConfiguration<Currency>
{
    public void Configure(EntityTypeBuilder<Currency> builder)
    {
        // Code is primary key (e.g., "TRY", "USD", "EUR")
        builder.HasKey(c => c.Code);

        builder.Property(c => c.Code)
            .HasMaxLength(3)
            .IsRequired();

        builder.Property(c => c.Name)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(c => c.Symbol)
            .HasMaxLength(10)
            .IsRequired();

        builder.Property(c => c.NumericCode)
            .HasMaxLength(3)
            .IsRequired();

        builder.Property(c => c.DecimalPlaces)
            .HasDefaultValue(2);

        builder.Property(c => c.IsActive)
            .HasDefaultValue(true);

        // Index on name for search
        builder.HasIndex(c => c.Name);

        // Index on numeric code for lookups
        builder.HasIndex(c => c.NumericCode);
    }
}
