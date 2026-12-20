using System.Net;
using System.Net.Http.Json;
using EtherFlower.Api.Contracts;
using EtherFlower.Core.Entities;
using EtherFlower.Tests.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace EtherFlower.Tests.Api;

public class CatalogApiTests(ApiFixture api) : IClassFixture<ApiFixture>
{
    /// <summary>Tworzy osobną kategorię z produktami, żeby test nie zależał od danych przykładowych.</summary>
    private async Task<string> SeedCategoryAsync(params (string Name, decimal Price)[] products)
    {
        var categorySlug = "kat-" + Guid.NewGuid().ToString("N")[..8];
        await api.ExecuteDbAsync(async db =>
        {
            var category = new Category { Name = "Kategoria " + categorySlug, Slug = categorySlug };
            db.Categories.Add(category);
            foreach (var (name, price) in products)
            {
                db.Products.Add(new Product
                {
                    Slug = "s-" + Guid.NewGuid().ToString("N")[..10],
                    Name = name,
                    ShortDescription = name,
                    Description = name,
                    Price = price,
                    Stock = 5,
                    Category = category
                });
            }
            await db.SaveChangesAsync();
        });
        return categorySlug;
    }

    private async Task<PagedResult<ProductListItemDto>> GetProductsAsync(string query)
    {
        using var client = api.CreateClient();
        var result = await client.GetFromJsonAsync<PagedResult<ProductListItemDto>>("/api/products?" + query, ApiFixture.Json);
        return result!;
    }

    [Fact]
    public async Task Products_are_paged()
    {
        var category = await SeedCategoryAsync(Enumerable.Range(1, 15).Select(i => ($"Produkt {i:00}", 10m + i)).ToArray());

        var first = await GetProductsAsync($"category={category}&pageSize=10&sort=Name");
        var second = await GetProductsAsync($"category={category}&pageSize=10&sort=Name&page=2");

        Assert.Equal(15, first.TotalCount);
        Assert.Equal(2, first.TotalPages);
        Assert.Equal(10, first.Items.Count);
        Assert.Equal(5, second.Items.Count);
        Assert.Empty(first.Items.Select(i => i.Slug).Intersect(second.Items.Select(i => i.Slug))); // strony się nie nakładają
    }

    [Fact]
    public async Task Products_can_be_sorted_by_price()
    {
        var category = await SeedCategoryAsync(("Drogi", 90m), ("Tani", 5m), ("Średni", 40m));

        var ascending = await GetProductsAsync($"category={category}&sort=PriceAsc");
        var descending = await GetProductsAsync($"category={category}&sort=PriceDesc");

        Assert.Equal(new[] { 5m, 40m, 90m }, ascending.Items.Select(i => i.Price));
        Assert.Equal(new[] { 90m, 40m, 5m }, descending.Items.Select(i => i.Price));
    }

    [Fact]
    public async Task Search_ignores_case_and_treats_wildcards_literally()
    {
        var category = await SeedCategoryAsync(("Smocza Łuska", 10m), ("Elfi Łuk", 10m));

        var byName = await GetProductsAsync($"category={category}&search=SMOCZA");
        var percent = await GetProductsAsync($"category={category}&search=%25");   // "%" – bez escapowania pasowałoby do wszystkiego

        Assert.Equal(new[] { "Smocza Łuska" }, byName.Items.Select(i => i.Name));
        Assert.Empty(percent.Items);
    }

    [Fact]
    public async Task Price_range_filters_products()
    {
        var category = await SeedCategoryAsync(("A", 10m), ("B", 50m), ("C", 100m));

        var result = await GetProductsAsync($"category={category}&minPrice=20&maxPrice=60");

        Assert.Equal(new[] { "B" }, result.Items.Select(i => i.Name));
    }

    [Theory]
    [InlineData("page=0")]
    [InlineData("pageSize=0")]
    [InlineData("pageSize=500")]
    [InlineData("sort=Nieistniejace")]
    public async Task Invalid_query_parameters_return_400(string query)
    {
        using var client = api.CreateClient();

        var response = await client.GetAsync("/api/products?" + query);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Inactive_products_are_hidden_from_the_shop()
    {
        var slug = await api.SeedProductAsync(isActive: false);
        using var client = api.CreateClient();

        var detail = await client.GetAsync($"/api/products/{slug}");
        var list = await client.GetFromJsonAsync<PagedResult<ProductListItemDto>>($"/api/products?search={slug}", ApiFixture.Json);

        Assert.Equal(HttpStatusCode.NotFound, detail.StatusCode);
        Assert.Empty(list!.Items);
    }

    [Fact]
    public async Task Product_detail_reports_availability()
    {
        var available = await api.SeedProductAsync(stock: 3);
        var soldOut = await api.SeedProductAsync(stock: 0);
        var digital = await api.SeedProductAsync(stock: 0, type: ProductType.Digital);
        using var client = api.CreateClient();

        Assert.True((await client.GetFromJsonAsync<ProductDetailDto>($"/api/products/{available}", ApiFixture.Json))!.InStock);
        Assert.False((await client.GetFromJsonAsync<ProductDetailDto>($"/api/products/{soldOut}", ApiFixture.Json))!.InStock);
        Assert.True((await client.GetFromJsonAsync<ProductDetailDto>($"/api/products/{digital}", ApiFixture.Json))!.InStock);
    }

    [Fact]
    public async Task Categories_count_only_active_products()
    {
        var category = await SeedCategoryAsync(("Widoczny", 10m), ("Drugi", 10m));
        await api.ExecuteDbAsync(async db =>
        {
            var hidden = await db.Products.FirstAsync(p => p.Category.Slug == category);
            hidden.IsActive = false;
            await db.SaveChangesAsync();
        });
        using var client = api.CreateClient();

        var categories = await client.GetFromJsonAsync<List<CategoryDto>>("/api/categories", ApiFixture.Json);

        Assert.Equal(1, categories!.Single(c => c.Slug == category).ProductCount);
    }

    [Fact]
    public async Task Lore_articles_can_be_filtered_by_section()
    {
        await api.ExecuteDbAsync(async db =>
        {
            db.LoreArticles.Add(new LoreArticle { Slug = "lore-" + Guid.NewGuid().ToString("N")[..8], Title = "T", Summary = "S", ContentMd = "C", Section = LoreSection.Classes });
            await db.SaveChangesAsync();
        });
        using var client = api.CreateClient();

        var classes = await client.GetFromJsonAsync<List<LoreArticleListItemDto>>("/api/lore?section=Classes", ApiFixture.Json);

        Assert.NotEmpty(classes!);
        Assert.All(classes!, a => Assert.Equal(LoreSection.Classes, a.Section));
        Assert.Equal(HttpStatusCode.NotFound, (await client.GetAsync("/api/lore/nie-ma-takiego")).StatusCode);
    }
}
