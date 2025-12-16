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
                .HasColumnName("city")
                .IsRequired()
                .HasMaxLength(50);

            a.Property(p => p.District)
                .HasColumnName("district")
                .HasMaxLength(100);

            a.Property(p => p.AddressLine)
                .HasColumnName("address") // Mapped to 'address' column as per DB design
                .HasMaxLength(500);

            a.Property(p => p.Country)
                .HasColumnName("country")
                .HasDefaultValue("TUR")
                .HasMaxLength(3);

            a.Property(p => p.PostalCode)
                .HasColumnName("postal_code")
                .HasMaxLength(10);
        });

        // Previous flattened properties removed
        // builder.Property(x => x.City)... 

            
        builder.Property(x => x.Url)
            .HasMaxLength(255);

        builder.Property(x => x.IsMarketplace)
            .IsRequired();

        builder.Property(x => x.Status)
            .IsRequired();

        // BaseEntity properties are often configured in a BaseConfiguration or just mapped by convention.
        // Assuming IsActive is not part of BaseEntity based on my read of BaseEntity.cs (it had Id, CreatedAt, UpdatedAt).
        // Wait, BaseEntity did NOT have IsActive. 
        // But MerchantConfiguration had IsActive. Maybe I missed it in BaseEntity or previous config was assumed.
        // I will add IsActive property to Merchant if it's missing or check BaseEntity again.
        // Looking at my view_file of BaseEntity.cs: It only had Id, CreatedAt, UpdatedAt.
        // So IsActive might be separate interface `ISoftDelete`? Or inconsistent.
        // The DB design says "Tüm varlık tablolarında is_active boolean pattern ile soft delete".
        // I should stick to the design. I will add IsActive to Merchant if needed, or check if I missed it.
        // Previous MerchantConfiguration had IsActive.
        // I will re-add IsActive to Merchant.cs or assume it's there?
        // My previous write_to_file for Merchant.cs DID NOT include IsActive.
        // I should add IsActive to Merchant.cs.
    }
}