using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Payment.Domain.Entities;
using Payment.Domain.Enums;
using Payment.Infrastructure.Persistence.Converters;

namespace Payment.Infrastructure.Persistence.Configurations;

public class TransactionConfiguration : IEntityTypeConfiguration<Transaction>
{
    public void Configure(EntityTypeBuilder<Transaction> builder)
    {
        builder.HasKey(t => t.Id);
        
        // Optimistic Concurrency using PostgreSQL's xmin system column
        builder.Property(t => t.RowVersion)
            .HasColumnName("xmin")
            .HasColumnType("xid")
            .ValueGeneratedOnAddOrUpdate()
            .IsConcurrencyToken();
        
        // Properties - Monetary values with DECIMAL(19,4)
        builder.Property(t => t.BasketId).HasMaxLength(100);
        builder.Property(t => t.ExternalId).HasMaxLength(100);
        builder.Property(t => t.Description).HasMaxLength(255);
        builder.Property(t => t.Amount).HasPrecision(19, 4);
        builder.Property(t => t.Currency).HasMaxLength(3).IsRequired();
        // TotalRefundedAmount and TotalCapturedAmount are now computed properties (not persisted)
        builder.Ignore(t => t.TotalCapturedAmount);
        // ErrorCode and ErrorMessage are now in TransactionDetails entity
        builder.Property(t => t.MaskedCardNumber).HasMaxLength(19);
        builder.Property(t => t.CardBrand)
            .HasConversion(new EnumToScreamingSnakeCaseConverter<CardBrand>())
            .HasMaxLength(20);
        builder.Property(t => t.CardHolderName).HasMaxLength(100);
        builder.Property(t => t.BankCode).HasMaxLength(10);
        
        // Boolean flags
        builder.Property(t => t.Is3DSecure).HasDefaultValue(false);
        builder.Property(t => t.IsActive).HasDefaultValue(true);
        // DCC fields removed per DBML alignment
        
        // Enums - SCREAMING_SNAKE_CASE conversion
        builder.Property(t => t.Status)
            .HasConversion(new EnumToScreamingSnakeCaseConverter<TransactionStatus>())
            .HasMaxLength(30);
        builder.Property(t => t.OperationType)
            .HasConversion(new EnumToScreamingSnakeCaseConverter<OperationType>())
            .HasMaxLength(20);
        builder.Property(t => t.PaymentType)
            .HasConversion(new EnumToScreamingSnakeCaseConverter<PaymentType>())
            .HasMaxLength(20);
        
        // Relationships
        builder.HasOne(t => t.Merchant)
            .WithMany()
            .HasForeignKey(t => t.MerchantId)
            .OnDelete(DeleteBehavior.Restrict);
            
        builder.HasOne(t => t.ConnectorConfig)
            .WithMany()
            .HasForeignKey(t => t.ConnectorConfigId)
            .OnDelete(DeleteBehavior.Restrict);
        
        // Note: Buyer relationship is configured in BuyerConfiguration
        
        // TransactionDetails 1:1 relationship
        builder.HasOne(t => t.Details)
            .WithOne(d => d.Transaction)
            .HasForeignKey<TransactionDetails>(d => d.TransactionId)
            .OnDelete(DeleteBehavior.Cascade);
            
        builder.HasMany(t => t.BasketItems)
            .WithOne(i => i.Transaction)
            .HasForeignKey(i => i.TransactionId)
            .OnDelete(DeleteBehavior.Cascade);
        
        builder.HasMany(t => t.Captures)
            .WithOne()
            .HasForeignKey(c => c.TransactionId)
            .OnDelete(DeleteBehavior.Cascade);
        
        // Indexes
        builder.HasIndex(t => t.MerchantId);
        builder.HasIndex(t => t.BasketId);
        builder.HasIndex(t => t.ExternalId);
        builder.HasIndex(t => t.Status);
        builder.HasIndex(t => t.CreatedAt);
        builder.HasIndex(t => t.BankCode);
        
        // Composite indexes for common queries
        builder.HasIndex(t => new { t.MerchantId, t.Status, t.CreatedAt })
            .HasDatabaseName("idx_transactions_merchant_status_date");
        builder.HasIndex(t => new { t.ConnectorConfigId, t.CreatedAt })
            .HasDatabaseName("idx_transactions_connector_date");
    }
}
