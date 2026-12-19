using System.Text.RegularExpressions;
using EtherFlower.Core.Entities;
using EtherFlower.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace EtherFlower.Infrastructure.Data;

public class EtherFlowerDbContext(DbContextOptions<EtherFlowerDbContext> options)
    : IdentityDbContext<AppUser>(options)
{
    public DbSet<LoreArticle> LoreArticles => Set<LoreArticle>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<ProductImage> ProductImages => Set<ProductImage>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();
    public DbSet<Resource> Resources => Set<Resource>();
    public DbSet<ResourceDownload> ResourceDownloads => Set<ResourceDownload>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Najpierw konfiguracja tabel Identity (użytkownicy, role...).
        base.OnModelCreating(modelBuilder);

        // Czytelne nazwy tabel zamiast AspNetUsers, AspNetRoles itd.
        modelBuilder.Entity<AppUser>().ToTable("users");
        modelBuilder.Entity<IdentityRole>().ToTable("roles");
        modelBuilder.Entity<IdentityUserRole<string>>().ToTable("user_roles");
        modelBuilder.Entity<IdentityUserClaim<string>>().ToTable("user_claims");
        modelBuilder.Entity<IdentityUserLogin<string>>().ToTable("user_logins");
        modelBuilder.Entity<IdentityUserToken<string>>().ToTable("user_tokens");
        modelBuilder.Entity<IdentityRoleClaim<string>>().ToTable("role_claims");
        modelBuilder.Entity<AppUser>().Property(u => u.DisplayName).HasMaxLength(100);

        // Wszystkie klasy IEntityTypeConfiguration<T> z folderu Configurations.
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(EtherFlowerDbContext).Assembly);

        ApplySnakeCaseNames(modelBuilder);
    }

    /// <summary>
    /// Konwencja nazewnicza PostgreSQL: Products → products, CategoryId → category_id.
    /// Nazwy kluczy, indeksów i FK EF Core wylicza z nazw tabel i kolumn, więc zmieniają się automatycznie.
    /// </summary>
    private static void ApplySnakeCaseNames(ModelBuilder modelBuilder)
    {
        foreach (var entity in modelBuilder.Model.GetEntityTypes())
        {
            var table = entity.GetTableName();
            if (table is not null)
                entity.SetTableName(ToSnakeCase(table));

            foreach (var property in entity.GetProperties())
            {
                // Token współbieżności (uint + IsRowVersion) Npgsql mapuje na systemową kolumnę xmin – nie ruszamy.
                if (property.IsConcurrencyToken && property.ClrType == typeof(uint))
                    continue;

                property.SetColumnName(ToSnakeCase(property.Name));
            }
        }
    }

    private static string ToSnakeCase(string name) =>
        Regex.Replace(name, "(?<=[a-z0-9])([A-Z])", "_$1").ToLowerInvariant();
}
