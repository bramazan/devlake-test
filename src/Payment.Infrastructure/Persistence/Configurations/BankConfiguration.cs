using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Payment.Domain.Entities;

namespace Payment.Infrastructure.Persistence.Configurations;

public class BankConfiguration : IEntityTypeConfiguration<Bank>
{
    public void Configure(EntityTypeBuilder<Bank> builder)
    {
        builder.ToTable("banks");

        builder.HasKey(b => b.Id);

        builder.Property(b => b.Code)
            .HasMaxLength(10)
            .IsRequired();

        builder.HasIndex(b => b.Code)
            .IsUnique();

        builder.Property(b => b.Name)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(b => b.LogoUrl)
            .HasMaxLength(500);

        builder.Property(b => b.IsActive)
            .HasDefaultValue(true);

        builder.Property(b => b.CreatedAt)
            .IsRequired();

        builder.Property(b => b.UpdatedAt);
            
        builder.HasMany(b => b.Connectors)
            .WithOne(c => c.Bank)
            .HasForeignKey(c => c.BankId)
            .OnDelete(DeleteBehavior.Restrict);
            
        builder.HasMany(b => b.CommissionRates)
            .WithOne(r => r.Bank)
            .HasForeignKey(r => r.BankId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
