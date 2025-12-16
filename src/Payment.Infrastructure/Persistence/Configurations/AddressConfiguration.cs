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
        builder.HasKey(a => a.Id);
        
        // Address type enum
        builder.Property(a => a.AddressType)
            .HasConversion(new EnumToScreamingSnakeCaseConverter<AddressType>())
            .HasMaxLength(20)
            .IsRequired();
        
        builder.Property(a => a.ContactName).HasMaxLength(200).IsRequired();
        builder.OwnsOne(a => a.Info, info =>
        {
            info.Property(p => p.City).HasMaxLength(100).IsRequired();
            info.Property(p => p.District).HasMaxLength(100);
            info.Property(p => p.Country).HasMaxLength(3).HasDefaultValue("TUR").IsRequired();
            info.Property(p => p.PostalCode).HasMaxLength(20);
            info.Property(p => p.AddressLine).IsRequired();
        });
        
        // Audit fields
        builder.Property(a => a.CreatedBy);
        builder.Property(a => a.UpdatedBy);
        
        // Soft delete
        builder.Property(a => a.IsActive).HasDefaultValue(true);
        
        // Query filter for soft delete
        builder.HasQueryFilter(a => a.IsActive);
    }
}
