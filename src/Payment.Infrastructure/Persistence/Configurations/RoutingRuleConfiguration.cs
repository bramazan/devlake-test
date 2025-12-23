using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Payment.Domain.Entities;

namespace Payment.Infrastructure.Persistence.Configurations;

public class RoutingRuleConfiguration : IEntityTypeConfiguration<RoutingRule>
{
    public void Configure(EntityTypeBuilder<RoutingRule> builder)
    {
        builder.ToTable("routing_rules");

        builder.HasKey(r => r.Id);
        builder.Property(r => r.Id)
            .ValueGeneratedOnAdd(); // serial (auto-increment)

        builder.Property(r => r.Name)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(r => r.Priority)
            .HasColumnType("smallint")
            .IsRequired();

        builder.Property(r => r.TargetConnectorConfigId)
            .IsRequired();

        builder.Property(r => r.FallbackConnectorConfigId);

        builder.Property(r => r.Conditions)
            .HasColumnType("jsonb")
            .IsRequired();

        builder.Property(r => r.IsActive)
            .HasDefaultValue(true);

        builder.Property(r => r.CreatedAt)
            .IsRequired();

        builder.Property(r => r.UpdatedAt);

        // Relationships
        builder.HasOne(r => r.TargetConnectorConfig)
            .WithMany()
            .HasForeignKey(r => r.TargetConnectorConfigId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(r => r.FallbackConnectorConfig)
            .WithMany()
            .HasForeignKey(r => r.FallbackConnectorConfigId)
            .OnDelete(DeleteBehavior.SetNull);

        // Indexes
        builder.HasIndex(r => r.Priority);
    }
}


