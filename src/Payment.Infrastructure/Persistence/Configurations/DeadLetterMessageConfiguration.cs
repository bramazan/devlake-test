using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Payment.Domain.Entities;

namespace Payment.Infrastructure.Persistence.Configurations;

public class DeadLetterMessageConfiguration : IEntityTypeConfiguration<DeadLetterMessage>
{
    public void Configure(EntityTypeBuilder<DeadLetterMessage> builder)
    {
        builder.ToTable("dead_letter_messages");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .HasColumnName("id")
            .IsRequired();

        builder.Property(x => x.QueueName)
            .HasColumnName("queue_name")
            .HasMaxLength(255)
            .IsRequired();

        builder.Property(x => x.MessageType)
            .HasColumnName("message_type")
            .HasMaxLength(255)
            .IsRequired();

        builder.Property(x => x.MessageBody)
            .HasColumnName("message_body")
            .HasColumnType("text")
            .IsRequired();

        builder.Property(x => x.ErrorMessage)
            .HasColumnName("error_message")
            .HasColumnType("text")
            .IsRequired();

        builder.Property(x => x.StackTrace)
            .HasColumnName("stack_trace")
            .HasColumnType("text");

        builder.Property(x => x.RetryCount)
            .HasColumnName("retry_count")
            .HasDefaultValue(0)
            .IsRequired();

        builder.Property(x => x.FailedAt)
            .HasColumnName("failed_at")
            .IsRequired();

        builder.Property(x => x.RetriedAt)
            .HasColumnName("retried_at");

        builder.Property(x => x.RetriedBy)
            .HasColumnName("retried_by")
            .HasMaxLength(255);

        builder.Property(x => x.Status)
            .HasColumnName("status")
            .HasConversion<int>()
            .HasDefaultValue(DlqStatus.Pending)
            .IsRequired();

        builder.Property(x => x.CreatedAt)
            .HasColumnName("created_at")
            .IsRequired();

        builder.Property(x => x.UpdatedAt)
            .HasColumnName("updated_at");

        // Indexes for query performance
        builder.HasIndex(x => x.QueueName)
            .HasDatabaseName("idx_dlq_queue_name");

        builder.HasIndex(x => x.FailedAt)
            .HasDatabaseName("idx_dlq_failed_at")
            .IsDescending();

        builder.HasIndex(x => x.Status)
            .HasDatabaseName("idx_dlq_status");

        builder.HasIndex(x => new { x.QueueName, x.Status, x.FailedAt })
            .HasDatabaseName("idx_dlq_composite")
            .IsDescending(false, false, true);
    }
}
