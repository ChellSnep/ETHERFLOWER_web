using EtherFlower.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EtherFlower.Infrastructure.Data.Configurations;

public class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> b)
    {
        // Ograniczenia CHECK pilnowane przez samą bazę, niezależnie od kodu aplikacji.
        b.ToTable(t =>
        {
            t.HasCheckConstraint("CK_products_price", "price >= 0");
            t.HasCheckConstraint("CK_products_stock", "stock >= 0");
        });

        b.Property(p => p.Slug).HasMaxLength(120);
        b.HasIndex(p => p.Slug).IsUnique();
        b.Property(p => p.Name).HasMaxLength(200);
        b.Property(p => p.ShortDescription).HasMaxLength(500);
        b.Property(p => p.Price).HasPrecision(10, 2);
        b.Property(p => p.Type).HasConversion<string>().HasMaxLength(20);
        b.HasIndex(p => new { p.CategoryId, p.IsActive });

        // Optymistyczna współbieżność: Npgsql mapuje uint + IsRowVersion na kolumnę systemową xmin.
        b.Property(p => p.Version).IsRowVersion();

        // Nie da się usunąć kategorii, która ma produkty.
        b.HasOne(p => p.Category)
            .WithMany(c => c.Products)
            .HasForeignKey(p => p.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
