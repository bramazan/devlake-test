using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Payment.Domain.Entities;
using Payment.Domain.Enums;
using Payment.Infrastructure.Persistence.Converters;

namespace Payment.Infrastructure.Persistence.Configurations;

public class BinCodeConfiguration : IEntityTypeConfiguration<BinCode>
{
    public void Configure(EntityTypeBuilder<BinCode> builder)
    {
        builder.ToTable("bin_codes");

        builder.HasKey(e => e.Id);

        builder.Property(e => e.BinMin)
            .IsRequired();

        builder.Property(e => e.BinMax)
            .IsRequired();

        builder.Property(e => e.BankCode)
            .HasMaxLength(10);

        builder.Property(e => e.BankName)
            .HasMaxLength(100);

        builder.Property(e => e.CardType)
            .HasConversion(new EnumToScreamingSnakeCaseConverter<CardType>())
            .HasMaxLength(20);

        builder.Property(e => e.CardAssociation)
            .HasConversion(new EnumToScreamingSnakeCaseConverter<CardAssociation>())
            .HasMaxLength(20);

        builder.Property(e => e.CardBrand)
            .HasConversion(new EnumToScreamingSnakeCaseConverter<CardBrand>())
            .HasMaxLength(20);

        builder.Property(e => e.IsCommercial)
            .HasDefaultValue(false);

        // BaseEntity properties
        builder.Property(e => e.CreatedAt)
            .IsRequired();

        builder.Property(e => e.UpdatedAt);

        // Index for range queries
        builder.HasIndex(e => new { e.BinMin, e.BinMax })
            .HasDatabaseName("idx_bin_codes_range");
    }
}
