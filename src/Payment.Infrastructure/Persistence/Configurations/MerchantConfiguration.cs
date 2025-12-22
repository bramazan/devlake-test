using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Payment.Domain.Entities;

namespace Payment.Infrastructure.Persistence.Configurations;

public class MerchantConfiguration : IEntityTypeConfiguration<Merchant>
{
    public void Configure(EntityTypeBuilder<Merchant> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(255);

        builder.Property(x => x.LegalName)
            .HasMaxLength(255);

        builder.Property(x => x.TaxId)
            .IsRequired()
            .HasMaxLength(20);

        builder.HasIndex(x => x.TaxId)
            .IsUnique();

        builder.Property(x => x.TaxOffice)
            .HasMaxLength(100);

        // Turkey-specific fields
        builder.Property(x => x.BkmMemberId)
            .HasMaxLength(20);

        builder.Property(x => x.Iban)
            .HasMaxLength(34);

        builder.Property(x => x.IsMarketplace)
            .IsRequired();

        builder.Property(x => x.IsActive)
            .HasDefaultValue(true);

        // Address FK
        builder.HasOne(x => x.Address)
            .WithMany()
            .HasForeignKey(x => x.AddressId)
            .OnDelete(DeleteBehavior.SetNull);

        // Self-referencing hierarchy
        builder.HasOne(x => x.Parent)
            .WithMany(x => x.SubMerchants)
            .HasForeignKey(x => x.ParentId)
            .OnDelete(DeleteBehavior.Restrict);

        // Indexes
        builder.HasIndex(x => x.IsActive);
        builder.HasIndex(x => x.ParentId);
    }
}