using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Payment.Domain.Entities;

namespace Payment.Infrastructure.Persistence.Configurations;

public class ApiLogConfiguration : IEntityTypeConfiguration<ApiLog>
{
    public void Configure(EntityTypeBuilder<ApiLog> builder)
    {
        builder.ToTable("api_logs");
        
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id)
            .HasColumnName("id");
        
        builder.Property(x => x.TransactionId)
            .HasColumnName("transaction_id");
        
        builder.Property(x => x.CorrelationId)
            .HasColumnName("correlation_id")
            .HasMaxLength(50);
        
        builder.Property(x => x.Direction)
            .HasColumnName("direction")
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsRequired();
        
        builder.Property(x => x.ProviderCode)
            .HasColumnName("provider_code")
            .HasMaxLength(20);
        
        builder.Property(x => x.Url)
            .HasColumnName("url")
            .HasMaxLength(500)
            .IsRequired();
        
        builder.Property(x => x.Method)
            .HasColumnName("method")
            .HasConversion<string>()
            .HasMaxLength(10)
            .IsRequired();
        
        builder.Property(x => x.RequestBody)
            .HasColumnName("request_body")
            .HasColumnType("text");
        
        builder.Property(x => x.ResponseBody)
            .HasColumnName("response_body")
            .HasColumnType("text");
        
        builder.Property(x => x.HttpStatusCode)
            .HasColumnName("http_status_code");
        
        builder.Property(x => x.LatencyMs)
            .HasColumnName("latency_ms");
        
        builder.Property(x => x.CreatedAt)
            .HasColumnName("created_at")
            .IsRequired();
        
        // Index for querying by transaction
        builder.HasIndex(x => x.TransactionId)
            .HasDatabaseName("ix_api_logs_transaction_id");
        
        // FK to Transaction (optional)
        builder.HasOne(x => x.Transaction)
            .WithMany()
            .HasForeignKey(x => x.TransactionId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
