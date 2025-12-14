using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Payment.Domain.Entities;

namespace Payment.Infrastructure.Persistence.Configurations;

public class BasketItemConfiguration : IEntityTypeConfiguration<BasketItem>
{
    public void Configure(EntityTypeBuilder<BasketItem> builder)
    {
        builder.ToTable("basket_items");
        
        builder.HasKey(i => i.Id);
        
        builder.Property(i => i.ExternalId).HasMaxLength(255);
        builder.Property(i => i.Name).HasMaxLength(255).IsRequired();
        builder.Property(i => i.Price).HasPrecision(19, 4);  // DECIMAL(19,4)
        
        builder.HasIndex(i => i.TransactionId);
    }
}
