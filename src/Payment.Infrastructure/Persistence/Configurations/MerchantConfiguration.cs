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
            .HasMaxLength(250); // Updated to 250 as per Analysis

        builder.Property(x => x.TaxId)
            .IsRequired()
            .HasMaxLength(20);

        builder.HasIndex(x => x.TaxId)
            .IsUnique();

        builder.Property(x => x.Mcc)
            .IsRequired()
            .HasMaxLength(4);

        builder.Property(x => x.Email)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(x => x.ContactPhone)
            .HasMaxLength(20);

        builder.OwnsOne(x => x.Address, a =>
        {
            a.Property(p => p.City)
                .IsRequired()
                .HasMaxLength(50);

            a.Property(p => p.District)
                .HasMaxLength(100);

            a.Property(p => p.AddressLine)
                .HasMaxLength(500);

            a.Property(p => p.Country)
                .HasDefaultValue("TUR")
                .HasMaxLength(3);

            a.Property(p => p.PostalCode)
                .HasMaxLength(10);
        });

        // Previous flattened properties removed
        // builder.Property(x => x.City)... 

            
        builder.Property(x => x.Url)
            .HasMaxLength(255);

        builder.Property(x => x.IsMarketplace)
            .IsRequired();

        builder.HasOne(x => x.Parent)
            .WithMany(x => x.SubMerchants)
            .HasForeignKey(x => x.ParentId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(x => x.Status)
            .IsRequired();
        
        // DCC (Dynamic Currency Conversion) Configuration
        builder.Property(x => x.DccEnabled)
            .HasDefaultValue(false);
        builder.Property(x => x.DccMarkupRate)
            .HasPrecision(6, 4)
            .HasDefaultValue(0.035m); // 3.5% default spread
        
        // DCC Index for filtering merchants with DCC enabled
        builder.HasIndex(x => x.DccEnabled)
            .HasFilter("dcc_enabled = true")
            .HasDatabaseName("idx_merchants_dcc_enabled");
    }
}