using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Payment.Domain.Entities;

namespace Payment.Infrastructure.Persistence.Configurations;

/// <summary>
/// EF Core configuration for SettlementItem entity.
/// </summary>
public class SettlementItemConfiguration : IEntityTypeConfiguration<SettlementItem>
{
    public void Configure(EntityTypeBuilder<SettlementItem> builder)
    {
        builder.ToTable("settlement_items");
        
        builder.HasKey(i => i.Id);
        
        // Unique constraint on settlement + transaction
        builder.HasIndex(i => new { i.SettlementId, i.TransactionId })
            .IsUnique();
        
        // Indexes for common queries
        builder.HasIndex(i => i.SettlementId);
        builder.HasIndex(i => i.TransactionId);
        
        // Property configurations
        builder.Property(i => i.GrossAmount).HasPrecision(19, 4);
        builder.Property(i => i.CommissionRate).HasPrecision(8, 4);
        builder.Property(i => i.CommissionAmount).HasPrecision(19, 4);
        builder.Property(i => i.FixedFee).HasPrecision(19, 4);
        builder.Property(i => i.NetAmount).HasPrecision(19, 4);
        builder.Property(i => i.ItemType).HasConversion<string>().HasMaxLength(10);
        
        // Navigation
        builder.HasOne(i => i.Transaction)
            .WithMany()
            .HasForeignKey(i => i.TransactionId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
