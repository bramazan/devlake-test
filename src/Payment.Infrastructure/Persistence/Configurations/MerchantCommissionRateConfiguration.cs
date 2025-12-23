using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Payment.Domain.Entities;
using Payment.Domain.Enums;
using Payment.Infrastructure.Persistence.Converters;

namespace Payment.Infrastructure.Persistence.Configurations;

public class MerchantCommissionRateConfiguration : IEntityTypeConfiguration<MerchantCommissionRate>
{
    public void Configure(EntityTypeBuilder<MerchantCommissionRate> builder)
    {
        builder.ToTable("merchant_commission_rates");

        builder.HasKey(m => m.Id);

        builder.Property(m => m.MerchantId).IsRequired();

        builder.Property(m => m.CardBrand)
            .HasConversion(new EnumToScreamingSnakeCaseConverter<CardBrand>())
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(m => m.CardType)
            .HasConversion(new EnumToScreamingSnakeCaseConverter<CardType>())
            .HasMaxLength(20);

        builder.Property(m => m.InstallmentCount).HasColumnType("smallint").HasDefaultValue(1);
        builder.Property(m => m.CommissionRate).HasPrecision(8, 4).IsRequired();
        builder.Property(m => m.FixedFee).HasPrecision(19, 4);

        builder.Property(m => m.ValidFrom);
        builder.Property(m => m.ValidTo);

        builder.Property(m => m.CreatedAt).IsRequired();
        builder.Property(m => m.UpdatedAt);

        builder.HasOne(m => m.Merchant)
            .WithMany()
            .HasForeignKey(m => m.MerchantId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(m => m.MerchantId);
    }
}
