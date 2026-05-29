using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ScaleCart.Models.Entities;

namespace ScaleCart.DataAccess.Configurations;

public class OrderItemConfiguration : IEntityTypeConfiguration<OrderItem>
{
    public void Configure(EntityTypeBuilder<OrderItem> builder)
    {
        builder.Property(oi => oi.UnitPrice).HasPrecision(18, 2);
        builder.Property(oi => oi.LineTotal).HasPrecision(18, 2);
        builder.Property(oi => oi.ProductName).HasMaxLength(200).IsRequired();
        builder.Property(oi => oi.UnitName).HasMaxLength(60).IsRequired();
        builder.Property(oi => oi.UnitSymbol).HasMaxLength(16).IsRequired();

        builder.HasOne(oi => oi.ProductUnit)
            .WithMany(pu => pu.OrderItems)
            .HasForeignKey(oi => oi.ProductUnitId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasOne(oi => oi.Unit)
            .WithMany()
            .HasForeignKey(oi => oi.UnitId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
