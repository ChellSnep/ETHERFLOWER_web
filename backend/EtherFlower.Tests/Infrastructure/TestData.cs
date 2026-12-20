using EtherFlower.Api.Contracts;
using EtherFlower.Core.Entities;
using EtherFlower.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace EtherFlower.Tests.Infrastructure;

public static class TestData
{
    public static async Task<Product> AddProductAsync(
        EtherFlowerDbContext db, string slug, decimal price = 10m, int stock = 10,
        ProductType type = ProductType.Physical, bool isActive = true)
    {
        var category = await db.Categories.FirstOrDefaultAsync() ?? new Category { Name = "Test", Slug = "test" };

        var product = new Product
        {
            Slug = slug,
            Name = $"Produkt {slug}",
            ShortDescription = "krótki opis",
            Description = "opis",
            Price = price,
            Stock = stock,
            Type = type,
            IsActive = isActive,
            Category = category
        };

        db.Products.Add(product);
        await db.SaveChangesAsync();
        return product;
    }

    public static CreateOrderRequest OrderRequest(string slug, int quantity, string email = "jan@example.com") => new()
    {
        Email = email,
        CustomerName = "Jan Kowalski",
        ShippingAddress = "ul. Testowa 1, Kraków",
        Items = [new OrderItemRequest { ProductSlug = slug, Quantity = quantity }]
    };
}
