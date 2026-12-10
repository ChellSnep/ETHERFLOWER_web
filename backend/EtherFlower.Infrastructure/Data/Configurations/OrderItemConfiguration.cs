using EtherFlower.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EtherFlower.Infrastructure.Data.Configurations;

public class OrderItemConfiguration : IEntityTypeConfiguration<OrderItem>
{
    public void Configure(EntityTypeBuilder<OrderItem> b)
    {
        // Klucz złożony: dany produkt występuje w zamówieniu najwyżej raz.
        b.HasKey(i => new { i.OrderId, i.ProductId });

        b.ToTable(t =>
        {
            t.HasCheckConstraint("CK_order_items_quantity", "quantity > 0");
            t.HasCheckConstraint("CK_order_items_unit_price", "unit_price >= 0");
        });

        b.Property(i => i.UnitPrice).HasPrecision(10, 2);

        b.HasOne(i => i.Order)
            .WithMany(o => o.Items)
            .HasForeignKey(i => i.OrderId)
            .OnDelete(DeleteBehavior.Cascade);

        // Produktu, który był kiedykolwiek kupiony, nie można usunąć (można go dezaktywować).
        b.HasOne(i => i.Product)
            .WithMany(p => p.OrderItems)
            .HasForeignKey(i => i.ProductId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
