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
        
        builder.Property(a => a.AddressType)
            .HasConversion(new EnumToScreamingSnakeCaseConverter<AddressType>())
            .HasMaxLength(20)
            .IsRequired();
        
        builder.Property(a => a.ContactName)
            .HasMaxLength(100);
        
        builder.Property(a => a.CityCode)
            .HasMaxLength(10)
            .IsRequired();
        
        builder.Property(a => a.Country)
            .HasMaxLength(3)
            .HasDefaultValue("TUR");
        
        builder.Property(a => a.AddressLine)
            .IsRequired();
        
        builder.Property(a => a.PostalCode)
            .HasMaxLength(10);
        
        builder.Property(a => a.IsActive)
            .HasDefaultValue(true);
        
        // City FK
        builder.HasOne(a => a.City)
            .WithMany()
            .HasForeignKey(a => a.CityCode)
            .OnDelete(DeleteBehavior.Restrict);
        
        // Indexes
        builder.HasIndex(a => a.CityCode);
        builder.HasIndex(a => a.AddressType);
    }
}
