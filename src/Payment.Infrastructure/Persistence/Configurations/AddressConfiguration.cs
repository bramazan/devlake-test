using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Payment.Domain.Entities;
using Payment.Domain.Enums;
using Payment.Infrastructure.Persistence.Converters;

namespace Payment.Infrastructure.Persistence.Configurations;

public class AddressConfiguration : IEntityTypeConfiguration<Address>
{
    public void Configure(EntityTypeBuilder<Address> builder)
    {
        builder.ToTable("addresses");
        
        builder.HasKey(a => a.Id);
        
        // Address type enum
        builder.Property(a => a.AddressType)
            .HasConversion(new EnumToScreamingSnakeCaseConverter<AddressType>())
            .HasMaxLength(20)
            .IsRequired();
        
        builder.Property(a => a.ContactName).HasMaxLength(200).IsRequired();
        builder.Property(a => a.City).HasMaxLength(100).IsRequired();
        builder.Property(a => a.District).HasMaxLength(100);
        builder.Property(a => a.Country).HasMaxLength(3).HasDefaultValue("TUR").IsRequired();
        builder.Property(a => a.PostalCode).HasMaxLength(20);
        builder.Property(a => a.AddressLine).IsRequired();
        
        // Audit fields
        builder.Property(a => a.CreatedBy);
        builder.Property(a => a.UpdatedBy);
        
        // Soft delete
        builder.Property(a => a.IsActive).HasDefaultValue(true);
        
        // Indexes
        builder.HasIndex(a => a.AddressType)
            .HasDatabaseName("idx_addresses_type");
        
        // Query filter for soft delete
        builder.HasQueryFilter(a => a.IsActive);
    }
}
