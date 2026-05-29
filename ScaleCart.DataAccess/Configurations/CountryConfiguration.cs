using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ScaleCart.Models.Entities;

namespace ScaleCart.DataAccess.Configurations;

public class CountryConfiguration : IEntityTypeConfiguration<Country>
{
    public void Configure(EntityTypeBuilder<Country> builder)
    {
        builder.HasIndex(c => c.Code).IsUnique();
        builder.Property(c => c.Code).HasMaxLength(2).IsRequired();
        builder.Property(c => c.Name).HasMaxLength(100).IsRequired();
        builder.Property(c => c.CurrencyCode).HasMaxLength(3).IsRequired();

        builder.HasOne(c => c.Currency)
            .WithMany(cur => cur.Countries)
            .HasForeignKey(c => c.CurrencyCode)
            .HasPrincipalKey(cur => cur.Code)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
