using EtherFlower.Core.Entities;
using EtherFlower.Infrastructure.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EtherFlower.Infrastructure.Data.Configurations;

public class OrderConfiguration : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> b)
    {
        b.ToTable(t => t.HasCheckConstraint("CK_orders_total", "total >= 0"));

        b.Property(o => o.Email).HasMaxLength(256);
        b.Property(o => o.CustomerName).HasMaxLength(200);
        b.Property(o => o.ShippingAddress).HasMaxLength(500);
        b.Property(o => o.Status).HasConversion<string>().HasMaxLength(20);
        b.Property(o => o.Total).HasPrecision(10, 2);

        b.HasIndex(o => o.Email);
        b.HasIndex(o => o.CreatedAt);
        b.HasIndex(o => o.UserId);

        // Konto użytkownika jest opcjonalne; po usunięciu konta zamówienia zostają (user_id = NULL).
        b.HasOne<AppUser>().WithMany().HasForeignKey(o => o.UserId).OnDelete(DeleteBehavior.SetNull);
    }
}
