using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Payment.Domain.Entities;
using Payment.Domain.Enums;
using Payment.Infrastructure.Persistence.Converters;

namespace Payment.Infrastructure.Persistence.Configurations;

public class TransactionDetailsConfiguration : IEntityTypeConfiguration<TransactionDetails>
{
    public void Configure(EntityTypeBuilder<TransactionDetails> builder)
    {
        // TransactionId is primary key (1:1 with Transaction)
        builder.HasKey(d => d.TransactionId);
        
        builder.Property(d => d.IpAddress)
            .HasColumnType("inet"); // IPv4/IPv6
        
        // Provider response info
        builder.Property(d => d.ProviderTransactionId)
            .HasMaxLength(100);
        
        builder.Property(d => d.AuthCode)
            .HasMaxLength(20);
        
        builder.Property(d => d.HostReference)
            .HasMaxLength(50);
        
        // 3D Secure fields
        builder.Property(d => d.SecureType)
            .HasConversion(new EnumToScreamingSnakeCaseConverter<SecureType>())
            .HasMaxLength(20);
        
        builder.Property(d => d.MdStatus)
            .HasMaxLength(1);
        
        builder.Property(d => d.Cavv)
            .HasMaxLength(50);
        
        builder.Property(d => d.Eci)
            .HasMaxLength(2);
        
        builder.Property(d => d.Xid)
            .HasMaxLength(50);
            
        // Added missing Md config
        builder.Property(d => d.Md)
             .HasMaxLength(500); // Token can be long
        
        builder.Property(d => d.ThreeDsServerTransId)
            .HasMaxLength(50);
        
        // Error handling
        builder.Property(d => d.ErrorCode)
            .HasMaxLength(20);
        
        builder.Property(d => d.ErrorMessage);
        
        // JSONB fields
        builder.Property(d => d.CustomData)
            .HasColumnType("jsonb");
        
        builder.Property(d => d.ProviderRawResponse)
            .HasColumnType("jsonb");
        
        // 1:1 relationship with Transaction
        // TransactionId is both PK and FK
        builder.HasOne(d => d.Transaction)
            .WithOne(t => t.Details)
            .HasForeignKey<TransactionDetails>(d => d.TransactionId)
            .OnDelete(DeleteBehavior.Cascade);
        
        // Ignore BaseEntity.Id since TransactionId is the PK
        builder.Ignore(d => d.Id);
    }
}
