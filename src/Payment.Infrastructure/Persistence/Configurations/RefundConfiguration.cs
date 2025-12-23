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
        builder.ToTable("refunds");

        builder.HasKey(r => r.Id);

        builder.Property(r => r.TransactionId)
            .IsRequired();

        builder.Property(r => r.Amount)
            .HasColumnType("DECIMAL(19,4)")
            .IsRequired();

        builder.Property(r => r.Reason)
            .HasMaxLength(255);

        builder.Property(r => r.Status)
            .HasConversion(new EnumToScreamingSnakeCaseConverter<SubOperationStatus>())
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(r => r.ProviderRefundId)
            .HasMaxLength(100);

        builder.Property(r => r.ErrorCode)
            .HasMaxLength(20);

        builder.Property(r => r.ErrorMessage)
            .HasColumnType("TEXT");

        // BaseEntity properties
        builder.Property(r => r.CreatedAt)
            .IsRequired();

        builder.Property(r => r.UpdatedAt);

        // Foreign key relationship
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
