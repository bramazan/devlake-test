using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Payment.Domain.Entities;

namespace Payment.Infrastructure.Persistence.Configurations;

public class CityConfiguration : IEntityTypeConfiguration<City>
{
    public void Configure(EntityTypeBuilder<City> builder)
    {
        // Code is primary key (e.g., "34" for Istanbul)
        builder.HasKey(c => c.Code);
        
        builder.Property(c => c.Code)
            .HasMaxLength(10)
            .IsRequired();
        
        builder.Property(c => c.Name)
            .HasMaxLength(100)
            .IsRequired();
        
        builder.Property(c => c.Country)
            .HasMaxLength(3)
            .HasDefaultValue("TUR");
        
        builder.Property(c => c.IsActive)
            .HasDefaultValue(true);
        
        // Index on name for search
        builder.HasIndex(c => c.Name);
    }
}
