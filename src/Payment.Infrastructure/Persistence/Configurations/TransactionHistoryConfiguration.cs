using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Payment.Domain.Entities;
using Payment.Domain.Enums;
using Payment.Infrastructure.Persistence.Converters;

namespace Payment.Infrastructure.Persistence.Configurations;

public class TransactionHistoryConfiguration : IEntityTypeConfiguration<TransactionHistory>
{
    public void Configure(EntityTypeBuilder<TransactionHistory> builder)
    {
        builder.ToTable("transaction_history");

        builder.HasKey(t => t.Id);

        builder.Property(t => t.TransactionId)
            .IsRequired();

        builder.Property(t => t.PreviousStatus)
            .HasConversion(new EnumToScreamingSnakeCaseConverter<TransactionStatus>())
            .HasMaxLength(30);

        builder.Property(t => t.NewStatus)
            .HasConversion(new EnumToScreamingSnakeCaseConverter<TransactionStatus>())
            .HasMaxLength(30)
            .IsRequired();

        builder.Property(t => t.Message).HasColumnType("text");

        builder.Property(t => t.CreatedAt).IsRequired();
        builder.Property(t => t.UpdatedAt);

        builder.HasOne(t => t.Transaction)
            .WithMany()
            .HasForeignKey(t => t.TransactionId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(t => t.TransactionId);
    }
}
