using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Payment.Domain.Entities;
using Payment.Domain.Enums;
using Payment.Infrastructure.Persistence.Converters;

namespace Payment.Infrastructure.Persistence.Configurations;

public class InstallmentInfoConfiguration : IEntityTypeConfiguration<InstallmentInfo>
{
    public void Configure(EntityTypeBuilder<InstallmentInfo> builder)
    {
        builder.ToTable("installment_info");

        builder.HasKey(i => i.Id);

        builder.Property(i => i.ConnectorId).IsRequired();

        builder.Property(i => i.BinPrefix).IsRequired();

        builder.Property(i => i.CardBrand)
            .HasConversion(new EnumToScreamingSnakeCaseConverter<CardBrand>())
            .HasMaxLength(20);

        builder.Property(i => i.IsCommercial).HasDefaultValue(false);

        builder.Property(i => i.Options).HasColumnType("jsonb").IsRequired();

        builder.Property(i => i.IsActive).HasDefaultValue(true);
        builder.Property(i => i.CreatedAt).IsRequired();
        builder.Property(i => i.UpdatedAt);

        builder.HasOne(i => i.Connector)
            .WithMany(c => c.InstallmentInfos)
            .HasForeignKey(i => i.ConnectorId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(i => new { i.ConnectorId, i.BinPrefix });
    }
}
