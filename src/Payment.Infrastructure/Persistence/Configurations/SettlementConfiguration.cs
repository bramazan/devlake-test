using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Payment.Domain.Entities;

namespace Payment.Infrastructure.Persistence.Configurations;

/// <summary>
/// EF Core configuration for Settlement entity.
/// </summary>
public class SettlementConfiguration : IEntityTypeConfiguration<Settlement>
{
    public void Configure(EntityTypeBuilder<Settlement> builder)
    {
        builder.ToTable("settlements");
        
        builder.HasKey(s => s.Id);
        
        // Unique constraint on merchant + period + currency
        builder.HasIndex(s => new { s.MerchantId, s.PeriodStart, s.PeriodEnd, s.Currency })
            .IsUnique();
        
        // Indexes for common queries
        builder.HasIndex(s => s.MerchantId);
        builder.HasIndex(s => s.SettlementDate);
        builder.HasIndex(s => s.Status);
        builder.HasIndex(s => new { s.PeriodStart, s.PeriodEnd });
        
        // Property configurations
        builder.Property(s => s.GrossAmount).HasPrecision(19, 4);
        builder.Property(s => s.TotalCommission).HasPrecision(19, 4);
        builder.Property(s => s.TotalFixedFees).HasPrecision(19, 4);
        builder.Property(s => s.NetAmount).HasPrecision(19, 4);
        builder.Property(s => s.Currency).HasMaxLength(3).IsRequired();
        builder.Property(s => s.Status).HasConversion<string>().HasMaxLength(20);
        
        // Navigation
        builder.HasOne(s => s.Merchant)
            .WithMany()
            .HasForeignKey(s => s.MerchantId)
            .OnDelete(DeleteBehavior.Restrict);
        
        builder.HasMany(s => s.Items)
            .WithOne(i => i.Settlement)
            .HasForeignKey(i => i.SettlementId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
