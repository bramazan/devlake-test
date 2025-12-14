using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Payment.Domain.Entities;

namespace Payment.Infrastructure.Persistence.Configurations;

public class BuyerConfiguration : IEntityTypeConfiguration<Buyer>
{
    public void Configure(EntityTypeBuilder<Buyer> builder)
    {
        builder.ToTable("buyers");
        
        builder.HasKey(b => b.Id);
        
        builder.Property(b => b.Name).HasMaxLength(100).IsRequired();
        builder.Property(b => b.Surname).HasMaxLength(100).IsRequired();
        builder.Property(b => b.Email).HasMaxLength(255).IsRequired();
        builder.Property(b => b.Phone).HasMaxLength(20);
        builder.Property(b => b.IdentityNumber).HasMaxLength(20);
        builder.Property(b => b.Locale).HasMaxLength(10);
        
        // Soft delete
        builder.Property(b => b.IsActive).HasDefaultValue(true);
        
        builder.HasIndex(b => b.TransactionId).IsUnique();
        
        // Query filter for soft delete
        builder.HasQueryFilter(b => b.IsActive);
    }
}
