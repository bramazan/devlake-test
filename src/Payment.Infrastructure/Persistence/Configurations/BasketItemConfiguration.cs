using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Payment.Domain.Entities;

namespace Payment.Infrastructure.Persistence.Configurations;

public class BasketItemConfiguration : IEntityTypeConfiguration<BasketItem>
{
    public void Configure(EntityTypeBuilder<BasketItem> builder)
    {
        builder.ToTable("basket_items");

        builder.HasKey(b => b.Id);

        builder.Property(b => b.TransactionId)
            .IsRequired();

        builder.Property(b => b.Name)
            .HasMaxLength(255)
            .IsRequired();

        builder.Property(b => b.Price)
            .HasColumnType("DECIMAL(19,4)")
            .IsRequired();

        builder.Property(b => b.Quantity)
            .HasColumnType("smallint")
            .HasDefaultValue(1);

        // BaseEntity properties
        builder.Property(b => b.CreatedAt)
            .IsRequired();

        builder.Property(b => b.UpdatedAt);

        // Relationships
        builder.HasOne(b => b.Transaction)
            .WithMany(t => t.BasketItems)
            .HasForeignKey(b => b.TransactionId)
            .OnDelete(DeleteBehavior.Cascade);

        // Indexes
        builder.HasIndex(b => b.TransactionId);
    }
}
