using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Payment.Domain.Entities;

namespace Payment.Infrastructure.Persistence.Configurations;

public class RoutingRuleConfiguration : IEntityTypeConfiguration<RoutingRule>
{
    public void Configure(EntityTypeBuilder<RoutingRule> builder)
    {
        builder.HasKey(e => e.Id);
        
        builder.Property(e => e.Name).HasMaxLength(100).IsRequired();
        builder.Property(e => e.BinNumber).HasMaxLength(8).IsRequired();
        builder.Property(e => e.TargetConnectorCode).HasMaxLength(50).IsRequired();
        builder.Property(e => e.MerchantId).HasMaxLength(50).IsRequired(false);
        
        // Indexes for fast lookup
        builder.HasIndex(e => new { e.MerchantId, e.BinNumber });
        builder.HasIndex(e => e.BinNumber);
        
        builder.Property(e => e.IsActive).HasDefaultValue(true);

        builder.Property(e => e.MinAmount)
            .HasPrecision(18, 2)
            .IsRequired(false);

        builder.Property(e => e.MaxAmount)
            .HasPrecision(18, 2)
            .IsRequired(false);
    }
}
