using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Payment.Domain.Entities;
using Payment.Domain.Enums;

namespace Payment.Infrastructure.Persistence.Configurations;

public class ConnectorConfigurationConfig : IEntityTypeConfiguration<ConnectorConfiguration>
{
    public void Configure(EntityTypeBuilder<ConnectorConfiguration> builder)
    {
        builder.ToTable("connector_configurations");

        builder.HasKey(c => c.Id);

        builder.Property(c => c.ConnectorId)
            .IsRequired();

        builder.Property(c => c.Name)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(c => c.Mode)
            .HasConversion<string>()
            .HasMaxLength(20)
            .HasDefaultValue(ConnectorMode.Test);

        // Credentials (as per DBML)
        builder.Property(c => c.ApiKey)
            .HasMaxLength(500);

        builder.Property(c => c.SecretKey)
            .HasMaxLength(500);

        builder.Property(c => c.Username)
            .HasMaxLength(100);

        builder.Property(c => c.Password)
            .HasMaxLength(500);

        builder.Property(c => c.TerminalId)
            .HasMaxLength(50);

        builder.Property(c => c.StoreId)
            .HasMaxLength(50);

        builder.Property(c => c.ExtraCredentials)
            .HasColumnType("jsonb");

        builder.Property(c => c.IsActive)
            .HasDefaultValue(true);

        builder.Property(c => c.CreatedAt)
            .IsRequired();

        builder.Property(c => c.UpdatedAt);
        
        // Relationships
        builder.HasOne(c => c.Connector)
            .WithMany(conn => conn.Configurations)
            .HasForeignKey(c => c.ConnectorId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}


