using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Payment.Domain.Entities;

namespace Payment.Infrastructure.Persistence.Configurations;

public class BinConfiguration : IEntityTypeConfiguration<Bin>
{
    public void Configure(EntityTypeBuilder<Bin> builder)
    {

        builder.HasKey(e => e.Id);

        builder.Property(e => e.BinRangeMin)
            .IsRequired();

        builder.Property(e => e.BinRangeMax)
            .IsRequired();

        // Composite index for efficient range queries
        builder.HasIndex(e => new { e.BinRangeMin, e.BinRangeMax })
            .HasDatabaseName("IX_Bins_BinRange");

        // Check constraint to ensure Min <= Max
        builder.ToTable(t => t.HasCheckConstraint("CK_Bins_RangeValid", "[BinRangeMin] <= [BinRangeMax]"));

        builder.Property(e => e.BankCode)
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(e => e.CardBrand)
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(e => e.CardType)
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(e => e.IsCommercial)
            .IsRequired();

        builder.Property(e => e.IsTurkish)
            .IsRequired();
    }
}
