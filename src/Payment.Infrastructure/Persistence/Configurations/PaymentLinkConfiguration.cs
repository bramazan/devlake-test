using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Payment.Domain.Entities;

namespace Payment.Infrastructure.Persistence.Configurations;

public class PaymentLinkConfiguration : IEntityTypeConfiguration<PaymentLink>
{
    public void Configure(EntityTypeBuilder<PaymentLink> builder)
    {
        builder.ToTable("payment_links");

        builder.HasKey(e => e.Id);

        builder.Property(e => e.MerchantId)
            .IsRequired();

        builder.Property(e => e.LinkToken)
            .HasMaxLength(64)
            .IsRequired();

        builder.Property(e => e.Amount)
            .HasColumnType("decimal(18,2)")
            .IsRequired();

        builder.Property(e => e.Currency)
            .HasMaxLength(3)
            .IsRequired();

        builder.Property(e => e.Description)
            .HasMaxLength(255)
            .IsRequired();
            
        builder.Property(e => e.ReferenceNumber)
            .HasMaxLength(50);

        builder.HasIndex(e => e.LinkToken)
            .IsUnique();
            
        builder.HasIndex(e => e.MerchantId);
    }
}
