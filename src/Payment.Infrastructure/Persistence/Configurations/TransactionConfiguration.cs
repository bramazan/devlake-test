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
        
        // Properties - Monetary values with DECIMAL(19,4)
        builder.Property(t => t.OrderId).HasMaxLength(100).IsRequired();
        builder.Property(t => t.ExternalId).HasMaxLength(255);
        builder.Property(t => t.Amount).HasPrecision(19, 4);
        builder.Property(t => t.PaidAmount).HasPrecision(19, 4);
        builder.Property(t => t.Currency).HasMaxLength(3).IsRequired();
        builder.Property(t => t.CommissionRate).HasPrecision(8, 4);
        builder.Property(t => t.CommissionAmount).HasPrecision(19, 4);
        builder.Property(t => t.TotalRefundedAmount).HasPrecision(19, 4).HasDefaultValue(0);
        builder.Property(t => t.ErrorCode).HasMaxLength(50);
        builder.Property(t => t.LedgerTransactionId).HasMaxLength(64);
        builder.Property(t => t.MaskedCardNumber).HasMaxLength(20);
        builder.Property(t => t.CardBrand).HasMaxLength(20);
        builder.Property(t => t.CardHolderName).HasMaxLength(100);
        
        // DCC (Dynamic Currency Conversion) Fields
        builder.Property(t => t.DccAccepted).HasDefaultValue(false);
        builder.Property(t => t.CardholderCurrency).HasMaxLength(3);
        builder.Property(t => t.CardholderAmount).HasPrecision(19, 4);
        builder.Property(t => t.DccExchangeRate).HasPrecision(10, 6);
        builder.Property(t => t.DccSpreadRate).HasPrecision(6, 4);
        builder.Property(t => t.DccMarkupAmount).HasPrecision(19, 4);
        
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
        builder.Property(t => t.PaymentMethod)
            .HasConversion(new EnumToScreamingSnakeCaseConverter<PaymentMethod>())
            .HasMaxLength(20);
        
        // Relationships
        builder.HasOne(t => t.Merchant)
            .WithMany()
            .HasForeignKey(t => t.MerchantId)
            .OnDelete(DeleteBehavior.Restrict);
            
        // builder.HasOne(t => t.SubMerchant)
        //     .WithMany()
        //     .HasForeignKey(t => t.SubMerchantId)
        //     .OnDelete(DeleteBehavior.Restrict);
            
        builder.HasOne(t => t.ConnectorConfig)
            .WithMany()
            .HasForeignKey(t => t.ConnectorConfigId)
            .OnDelete(DeleteBehavior.Restrict);
            
        // builder.HasOne(t => t.Card)
        //     .WithMany()
        //     .HasForeignKey(t => t.CardId)
        //     .OnDelete(DeleteBehavior.Restrict);
            
        builder.HasOne(t => t.Buyer)
            .WithOne(b => b.Transaction)
            .HasForeignKey<Buyer>(b => b.TransactionId)
            .OnDelete(DeleteBehavior.Cascade);
        
        // Address relationships - FK on Transaction side (NOT on Address)
        builder.HasOne(t => t.BillingAddress)
            .WithMany()  // Address can be used by multiple transactions
            .HasForeignKey(t => t.BillingAddressId)
            .OnDelete(DeleteBehavior.Restrict);
            
        builder.HasOne(t => t.ShippingAddress)
            .WithMany()  // Address can be used by multiple transactions
            .HasForeignKey(t => t.ShippingAddressId)
            .OnDelete(DeleteBehavior.Restrict);
            
        builder.HasMany(t => t.BasketItems)
            .WithOne(i => i.Transaction)
            .HasForeignKey(i => i.TransactionId)
            .OnDelete(DeleteBehavior.Cascade);
        
        builder.HasMany(t => t.Refunds)
            .WithOne(r => r.Transaction)
            .HasForeignKey(r => r.TransactionId)
            .OnDelete(DeleteBehavior.Cascade);
        
        // Indexes
        builder.HasIndex(t => t.MerchantId);
        builder.HasIndex(t => t.OrderId).IsUnique();
        builder.HasIndex(t => t.ExternalId);
        builder.HasIndex(t => t.Status);
        builder.HasIndex(t => t.CreatedAt);
        builder.HasIndex(t => t.LedgerTransactionId);
        
        // Composite indexes for common queries
        builder.HasIndex(t => new { t.MerchantId, t.Status, t.CreatedAt })
            .HasDatabaseName("idx_transactions_merchant_status_date");
        builder.HasIndex(t => new { t.ConnectorConfigId, t.CreatedAt })
            .HasDatabaseName("idx_transactions_connector_date");
        builder.HasIndex(t => t.TotalRefundedAmount)
            .HasFilter("total_refunded_amount > 0")
            .HasDatabaseName("idx_transactions_total_refunded");
        
        // DCC Indexes
        builder.HasIndex(t => t.DccAccepted)
            .HasFilter("dcc_accepted = true")
            .HasDatabaseName("idx_transactions_dcc_accepted");
        builder.HasIndex(t => t.CardholderCurrency)
            .HasFilter("cardholder_currency IS NOT NULL")
            .HasDatabaseName("idx_transactions_cardholder_currency");
    }
}
