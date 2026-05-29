using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ScaleCart.Models.Entities;

namespace ScaleCart.DataAccess.Configurations;

public class UnitConfiguration : IEntityTypeConfiguration<Unit>
{
    public void Configure(EntityTypeBuilder<Unit> builder)
    {
        builder.Property(u => u.Name).HasMaxLength(60).IsRequired();
        builder.Property(u => u.Symbol).HasMaxLength(16).IsRequired();
        builder.Property(u => u.Description).HasMaxLength(200);
        builder.HasIndex(u => u.Name).IsUnique();
    }
}
