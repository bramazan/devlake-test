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
        builder.ToTable("captures");

        builder.HasKey(c => c.Id);

        builder.Property(c => c.TransactionId)
            .IsRequired();

        builder.Property(c => c.Amount)
            .HasColumnType("DECIMAL(19,4)")
            .IsRequired();

        builder.Property(c => c.Status)
            .HasConversion(new EnumToScreamingSnakeCaseConverter<SubOperationStatus>())
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(c => c.ProviderCaptureId)
            .HasMaxLength(100);

        builder.Property(c => c.CompletedAt);

        // BaseEntity properties
        builder.Property(c => c.CreatedAt)
            .IsRequired();

        builder.Property(c => c.UpdatedAt);

        // Foreign key relationship
        builder.HasOne(c => c.Transaction)
            .WithMany(t => t.Captures)
            .HasForeignKey(c => c.TransactionId)
            .OnDelete(DeleteBehavior.Cascade);

        // Indexes
        builder.HasIndex(c => c.TransactionId);
        builder.HasIndex(c => c.Status);
        builder.HasIndex(c => c.CreatedAt);
    }
}
