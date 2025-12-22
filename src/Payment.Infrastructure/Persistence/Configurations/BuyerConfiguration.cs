using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Payment.Domain.Entities;

namespace Payment.Infrastructure.Persistence.Configurations;

public class BuyerConfiguration : IEntityTypeConfiguration<Buyer>
{
    public void Configure(EntityTypeBuilder<Buyer> builder)
    {
        builder.HasKey(b => b.Id);
        
        // Merchant's customer reference
        builder.Property(b => b.ExternalBuyerId)
            .HasMaxLength(100);
        
        // Personal info
        builder.Property(b => b.Name)
            .HasMaxLength(100);
        
        builder.Property(b => b.Surname)
            .HasMaxLength(100);
        
        builder.Property(b => b.IdentityNumber)
            .HasMaxLength(11);  // TC Kimlik = 11 digits
        
        // Contact info
        builder.Property(b => b.Email)
            .HasMaxLength(255);
        
        builder.Property(b => b.Phone)
            .HasMaxLength(20);
        
        builder.Property(b => b.IpAddress)
            .HasMaxLength(45); // IPv6 max length
        
        // Address FKs
        builder.HasOne(b => b.BillingAddress)
            .WithMany()
            .HasForeignKey(b => b.BillingAddressId)
            .OnDelete(DeleteBehavior.SetNull);
        
        builder.HasOne(b => b.ShippingAddress)
            .WithMany()
            .HasForeignKey(b => b.ShippingAddressId)
            .OnDelete(DeleteBehavior.SetNull);
        
        // Transaction relationship (optional 1:1)
        builder.HasOne(b => b.Transaction)
            .WithOne(t => t.Buyer)
            .HasForeignKey<Buyer>(b => b.TransactionId)
            .OnDelete(DeleteBehavior.SetNull);
        
        // Indexes
        builder.HasIndex(b => b.Email);
        builder.HasIndex(b => b.TransactionId);
        builder.HasIndex(b => b.ExternalBuyerId);  // For merchant lookups
        builder.HasIndex(b => b.IdentityNumber);   // For fraud detection
    }
}

