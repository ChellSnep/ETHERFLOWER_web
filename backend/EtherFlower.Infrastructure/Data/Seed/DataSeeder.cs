using EtherFlower.Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace EtherFlower.Infrastructure.Data.Seed;

/// <summary>Dane przykładowe. Wywoływane automatycznie przez EF Core po zastosowaniu migracji.</summary>
public static class DataSeeder
{
    public static async Task SeedAsync(EtherFlowerDbContext db, CancellationToken ct)
    {
        if (await db.Categories.AnyAsync(ct))
            return; // baza już zawiera dane

        var category = new Category { Name = "test Kategoria", Slug = "test-kategoria" };
        db.Categories.Add(category);

        db.Products.Add(new Product
        {
            Slug = "test-produkt",
            Name = "test Produkt",
            ShortDescription = "test Produkt",
            Description = "placeholder na produkt testowy",
            Price = 10.00m,
            Stock = 10,
            Type = ProductType.Physical,
            Category = category,
            Images = [new ProductImage { Url = "/images/products/test.jpg", AltText = "test Produkt" }]
        });

        db.LoreArticles.AddRange(
            new LoreArticle
            {
                Slug = "swiat",
                Title = "test Świat",
                Section = LoreSection.World,
                SortOrder = 1,
                Summary = "test Świat",
                ContentMd = "placeholder na świat testowy"
            },
            new LoreArticle
            {
                Slug = "zasady",
                Title = "test Zasady",
                Section = LoreSection.Rules,
                SortOrder = 1,
                Summary = "test Zasady",
                ContentMd = "placeholder na zasady testowy"
            },
            new LoreArticle
            {
                Slug = "klasy",
                Title = "test Klasy",
                Section = LoreSection.Classes,
                SortOrder = 1,
                Summary = "test Klasy",
                ContentMd = "placeholder na klasy testowy"
            });

        db.Resources.Add(new Resource
        {
            Slug = "zasady-startowe",
            Title = "test Zasady startowe",
            Type = ResourceType.Starter,
            Description = "placeholder na zasady startowe testowy",
            FileName = "etherflower-zasady-startowe.pdf",
            Version = "1.0"
        });

        await db.SaveChangesAsync(ct);
    }
}