using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Payment.Domain.Entities;
using Payment.Domain.Enums;

namespace Payment.Infrastructure.Persistence.Configurations;

public class ConnectorEntityConfiguration : IEntityTypeConfiguration<Connector>
{
    public void Configure(EntityTypeBuilder<Connector> builder)
    {
        builder.ToTable("connectors");

        builder.HasKey(c => c.Id);

        builder.Property(c => c.Name)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(c => c.Type)
            .HasConversion<string>()
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(c => c.IsActive)
            .HasDefaultValue(true);

        builder.Property(c => c.CreatedAt)
            .IsRequired();

        // UpdatedAt is nullable in BaseEntity, we allow null in DB
        builder.Property(c => c.UpdatedAt);

        // Relationships
        builder.HasOne(c => c.Bank)
            .WithMany(b => b.Connectors)
            .HasForeignKey(c => c.BankId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(c => c.Configurations)
            .WithOne(config => config.Connector)
            .HasForeignKey(config => config.ConnectorId)
            .OnDelete(DeleteBehavior.Cascade);
            
        builder.HasMany(c => c.InstallmentInfos)
            .WithOne(i => i.Connector)
            .HasForeignKey(i => i.ConnectorId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
