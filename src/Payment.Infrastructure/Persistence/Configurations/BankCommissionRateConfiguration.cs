using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Payment.Domain.Entities;
using Payment.Domain.Enums;
using Payment.Infrastructure.Persistence.Converters;

namespace Payment.Infrastructure.Persistence.Configurations;

public class BankCommissionRateConfiguration : IEntityTypeConfiguration<BankCommissionRate>
{
    public void Configure(EntityTypeBuilder<BankCommissionRate> builder)
    {
        builder.ToTable("bank_commission_rates");

        builder.HasKey(b => b.Id);

        builder.Property(b => b.BankId).IsRequired();

        builder.Property(b => b.CardBrand)
            .HasConversion(new EnumToScreamingSnakeCaseConverter<CardBrand>())
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(b => b.CardType)
            .HasConversion(new EnumToScreamingSnakeCaseConverter<CardType>())
            .HasMaxLength(20);

        builder.Property(b => b.InstallmentCount).HasColumnType("smallint").HasDefaultValue(1);
        builder.Property(b => b.CommissionRate).HasPrecision(8, 4).IsRequired();
        builder.Property(b => b.FixedFee).HasPrecision(19, 4);

        builder.Property(b => b.ValidFrom);
        builder.Property(b => b.ValidTo);

        builder.Property(b => b.CreatedAt).IsRequired();
        builder.Property(b => b.UpdatedAt);

        builder.HasOne(b => b.Bank)
            .WithMany(bank => bank.CommissionRates)
            .HasForeignKey(b => b.BankId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(b => b.BankId);
    }
}
