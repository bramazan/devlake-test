using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Payment.Domain.Entities;
using Payment.Domain.Enums;
using Payment.Infrastructure.Persistence.Converters;

namespace Payment.Infrastructure.Persistence.Configurations;

public class CaptureConfiguration : IEntityTypeConfiguration<Capture>
{
    public void Configure(EntityTypeBuilder<Capture> builder)
    {
        // Table name (will be snake_case via NamingConventions)
        builder.ToTable("captures");

        // Primary key
        builder.HasKey(c => c.Id);

        // Properties
        builder.Property(c => c.TransactionId)
            .IsRequired();

        builder.Property(c => c.Amount)
            .HasColumnType("DECIMAL(19,4)")
            .IsRequired();

        builder.Property(c => c.Currency)
            .HasMaxLength(3)
            .IsRequired();

        builder.Property(c => c.Status)
            .HasConversion(new EnumToScreamingSnakeCaseConverter<SubOperationStatus>())
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(c => c.ProviderCaptureId)
            .HasMaxLength(255);

        builder.Property(c => c.Reason)
            .HasMaxLength(500);

        builder.Property(c => c.ErrorCode)
            .HasMaxLength(50);

        builder.Property(c => c.ErrorMessage)
            .HasColumnType("TEXT");

        builder.Property(c => c.CompletedAt);

        // BaseEntity properties
        builder.Property(c => c.CreatedAt)
            .IsRequired();

        builder.Property(c => c.UpdatedAt)
            .IsRequired();

        // Foreign key relationship
        builder.HasOne(c => c.Transaction)
            .WithMany(t => t.Captures)
            .HasForeignKey(c => c.TransactionId)
            .OnDelete(DeleteBehavior.Cascade);

        // Indexes
        builder.HasIndex(c => c.TransactionId)
            .HasDatabaseName("idx_captures_transaction_id");

        builder.HasIndex(c => c.Status)
            .HasDatabaseName("idx_captures_status");

        builder.HasIndex(c => c.CreatedAt)
            .HasDatabaseName("idx_captures_created_at");

        builder.HasIndex(c => new { c.TransactionId, c.Status })
            .HasDatabaseName("idx_captures_transaction_status");
    }
}
