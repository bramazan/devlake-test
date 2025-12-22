using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Payment.Domain.Entities;
using Payment.Domain.Enums;
using Payment.Infrastructure.Persistence.Converters;

namespace Payment.Infrastructure.Persistence.Configurations;

public class RefundConfiguration : IEntityTypeConfiguration<Refund>
{
    public void Configure(EntityTypeBuilder<Refund> builder)
    {
        builder.HasKey(r => r.Id);
        
        // Monetary values
        builder.Property(r => r.Amount).HasPrecision(19, 4).IsRequired();
        builder.Property(r => r.Currency).HasMaxLength(3).IsRequired();
        
        // Status enum -> SCREAMING_SNAKE_CASE
        builder.Property(r => r.Status)
            .HasConversion(new EnumToScreamingSnakeCaseConverter<SubOperationStatus>())
            .HasMaxLength(20)
            .IsRequired();
        
        // Other fields
        builder.Property(r => r.ProviderRefundId).HasMaxLength(255);
        builder.Property(r => r.Reason).HasMaxLength(500);
        builder.Property(r => r.ErrorCode).HasMaxLength(50);
        builder.Property(r => r.ErrorMessage);
        
        // Relationship
        builder.HasOne(r => r.Transaction)
            .WithMany(t => t.Refunds)
            .HasForeignKey(r => r.TransactionId)
            .OnDelete(DeleteBehavior.Cascade);
        
        // Indexes
        builder.HasIndex(r => r.TransactionId);
        builder.HasIndex(r => r.Status);
        builder.HasIndex(r => r.CreatedAt);
    }
}
