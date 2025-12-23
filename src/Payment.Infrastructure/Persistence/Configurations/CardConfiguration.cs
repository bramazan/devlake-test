using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Payment.Domain.Entities;
using Payment.Domain.Enums;
using Payment.Infrastructure.Persistence.Converters;

namespace Payment.Infrastructure.Persistence.Configurations;

public class CardConfiguration : IEntityTypeConfiguration<Card>
{
    public void Configure(EntityTypeBuilder<Card> builder)
    {
        builder.ToTable("cards");

        builder.HasKey(c => c.Id);

        builder.Property(c => c.CardToken)
            .HasMaxLength(100)
            .IsRequired();

        builder.HasIndex(c => c.CardToken)
            .IsUnique();

        builder.Property(c => c.Last4)
            .HasColumnType("char(4)")
            .IsRequired();

        builder.Property(c => c.BinNumber)
            .IsRequired();

        builder.Property(c => c.CardAssociation)
            .HasConversion(new EnumToScreamingSnakeCaseConverter<CardAssociation>())
            .HasMaxLength(20);

        builder.Property(c => c.CardBrand)
            .HasConversion(new EnumToScreamingSnakeCaseConverter<CardBrand>())
            .HasMaxLength(20);

        builder.Property(c => c.CardType)
            .HasConversion(new EnumToScreamingSnakeCaseConverter<CardType>())
            .HasMaxLength(20);

        builder.Property(c => c.ExpiryMonth).HasColumnType("smallint");
        builder.Property(c => c.ExpiryYear).HasColumnType("smallint");
        builder.Property(c => c.HolderName).HasMaxLength(100);

        builder.Property(c => c.IsDefault).HasDefaultValue(false);
        builder.Property(c => c.IsActive).HasDefaultValue(true);

        builder.Property(c => c.CreatedAt).IsRequired();
        builder.Property(c => c.UpdatedAt);

        builder.HasOne(c => c.Buyer)
            .WithMany()
            .HasForeignKey(c => c.BuyerId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
