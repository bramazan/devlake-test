using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Payment.Domain.Entities;

namespace Payment.Infrastructure.Persistence.Configurations;

public class BinConfiguration : IEntityTypeConfiguration<Bin>
{
    public void Configure(EntityTypeBuilder<Bin> builder)
    {
        builder.ToTable("Bins");

        builder.HasKey(e => e.Id);

        builder.Property(e => e.BinCode)
            .HasMaxLength(8)
            .IsRequired();

        builder.HasIndex(e => e.BinCode)
            .IsUnique();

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
