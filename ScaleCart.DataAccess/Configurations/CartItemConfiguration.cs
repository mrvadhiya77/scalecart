using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ScaleCart.Models.Entities;

namespace ScaleCart.DataAccess.Configurations;

public class CartItemConfiguration : IEntityTypeConfiguration<CartItem>
{
    public void Configure(EntityTypeBuilder<CartItem> builder)
    {
        builder.HasIndex(c => new { c.UserId, c.ProductUnitId }).IsUnique();

        builder.HasOne(c => c.Product)
            .WithMany(p => p.CartItems)
            .HasForeignKey(c => c.ProductId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(c => c.ProductUnit)
            .WithMany(pu => pu.CartItems)
            .HasForeignKey(c => c.ProductUnitId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
