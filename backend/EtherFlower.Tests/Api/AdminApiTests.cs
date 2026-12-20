using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using EtherFlower.Api.Contracts;
using EtherFlower.Core.Entities;
using EtherFlower.Tests.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace EtherFlower.Tests.Api;

public class AdminApiTests(ApiFixture api) : IClassFixture<ApiFixture>
{
    private async Task<HttpClient> AdminClientAsync() => api.CreateClient(await api.LoginAdminAsync());

    private Task<int> ProductIdAsync(string slug) =>
        api.QueryDbAsync(db => db.Products.Where(p => p.Slug == slug).Select(p => p.Id).SingleAsync());

    private Task<int> StockAsync(string slug) =>
        api.QueryDbAsync(db => db.Products.Where(p => p.Slug == slug).Select(p => p.Stock).SingleAsync());

    private static AdminProductRequest ToRequest(AdminProductDto p) => new()
    {
        Slug = p.Slug,
        Name = p.Name,
        ShortDescription = p.ShortDescription,
        Description = p.Description,
        Price = p.Price,
        Stock = p.Stock,
        Type = p.Type,
        IsActive = p.IsActive,
        CategoryId = p.CategoryId,
        Images = [],
        Version = p.Version
    };

    private Task<int> CategoryIdAsync() => api.QueryDbAsync(async db =>
    {
        var category = await db.Categories.FirstOrDefaultAsync();
        if (category is null)
        {
            category = new Category { Name = "Admin test", Slug = "admin-test-" + Guid.NewGuid().ToString("N")[..6] };
            db.Categories.Add(category);
            await db.SaveChangesAsync();
        }
        return category.Id;
    });

    // ---------- produkty ----------

    [Fact]
    public async Task Admin_can_create_update_and_delete_a_product()
    {
        using var admin = await AdminClientAsync();
        var request = new AdminProductRequest
        {
            Slug = "nowy-" + Guid.NewGuid().ToString("N")[..8],
            Name = "Nowy produkt",
            ShortDescription = "krótki",
            Description = "opis",
            Price = 19.99m,
            Stock = 3,
            Type = ProductType.Physical,
            CategoryId = await CategoryIdAsync(),
            Images = [new AdminImageRequest { Url = "/a.jpg", AltText = "a" }]
        };

        var created = await admin.PostAsJsonAsync("/api/admin/products", request, ApiFixture.Json);
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        var product = await created.Content.ReadFromJsonAsync<AdminProductDto>(ApiFixture.Json);
        Assert.Single(product!.Images);

        var update = ToRequest(product);
        update.Name = "Zmieniona nazwa";
        update.Images = [];
        var updated = await admin.PutAsJsonAsync($"/api/admin/products/{product.Id}", update, ApiFixture.Json);
        Assert.Equal(HttpStatusCode.OK, updated.StatusCode);
        var afterUpdate = await updated.Content.ReadFromJsonAsync<AdminProductDto>(ApiFixture.Json);
        Assert.Equal("Zmieniona nazwa", afterUpdate!.Name);
        Assert.Empty(afterUpdate.Images);

        Assert.Equal(HttpStatusCode.NoContent, (await admin.DeleteAsync($"/api/admin/products/{product.Id}")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await admin.GetAsync($"/api/admin/products/{product.Id}")).StatusCode);
    }

    [Fact]
    public async Task Duplicate_slug_and_invalid_slug_are_rejected()
    {
        var existing = await api.SeedProductAsync();
        using var admin = await AdminClientAsync();
        var request = ToRequest((await admin.GetFromJsonAsync<AdminProductDto>($"/api/admin/products/{await ProductIdAsync(existing)}", ApiFixture.Json))!);
        request.Version = null;

        var duplicate = await admin.PostAsJsonAsync("/api/admin/products", request, ApiFixture.Json);
        request.Slug = "Zły Slug!";
        var invalid = await admin.PostAsJsonAsync("/api/admin/products", request, ApiFixture.Json);

        Assert.Equal(HttpStatusCode.Conflict, duplicate.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, invalid.StatusCode);
    }

    [Fact]
    public async Task Editing_with_a_stale_version_is_rejected_by_optimistic_concurrency()
    {
        var slug = await api.SeedProductAsync(stock: 5);
        var id = await ProductIdAsync(slug);
        using var admin = await AdminClientAsync();
        var opened = (await admin.GetFromJsonAsync<AdminProductDto>($"/api/admin/products/{id}", ApiFixture.Json))!;

        // W międzyczasie klient kupuje sztukę – zmienia się wiersz produktu, a więc jego kolumna xmin.
        using var shop = api.CreateClient();
        Assert.Equal(HttpStatusCode.Created,
            (await shop.PostAsJsonAsync("/api/orders", TestData.OrderRequest(slug, 1), ApiFixture.Json)).StatusCode);

        var stale = ToRequest(opened);
        stale.Name = "Edycja na starych danych";
        Assert.Equal(HttpStatusCode.Conflict, (await admin.PutAsJsonAsync($"/api/admin/products/{id}", stale, ApiFixture.Json)).StatusCode);

        var fresh = (await admin.GetFromJsonAsync<AdminProductDto>($"/api/admin/products/{id}", ApiFixture.Json))!;
        var retry = ToRequest(fresh);
        retry.Name = "Edycja na świeżych danych";
        Assert.Equal(HttpStatusCode.OK, (await admin.PutAsJsonAsync($"/api/admin/products/{id}", retry, ApiFixture.Json)).StatusCode);
        Assert.Equal(4, await StockAsync(slug));    // sprzedaż nie została nadpisana
    }

    [Fact]
    public async Task Product_that_was_ordered_cannot_be_deleted()
    {
        var slug = await api.SeedProductAsync(stock: 5);
        using var shop = api.CreateClient();
        await shop.PostAsJsonAsync("/api/orders", TestData.OrderRequest(slug, 1), ApiFixture.Json);
        using var admin = await AdminClientAsync();

        var response = await admin.DeleteAsync($"/api/admin/products/{await ProductIdAsync(slug)}");

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    // ---------- kategorie ----------

    [Fact]
    public async Task Category_with_products_cannot_be_deleted_but_an_empty_one_can()
    {
        using var admin = await AdminClientAsync();
        var slug = "kat-" + Guid.NewGuid().ToString("N")[..8];
        var created = await (await admin.PostAsJsonAsync("/api/admin/categories",
                new AdminCategoryRequest { Name = "Tymczasowa", Slug = slug }, ApiFixture.Json))
            .Content.ReadFromJsonAsync<AdminCategoryDto>(ApiFixture.Json);

        await api.ExecuteDbAsync(async db =>
        {
            db.Products.Add(new Product
            {
                Slug = "w-" + slug, Name = "n", ShortDescription = "k", Description = "o", Price = 1, Stock = 1, CategoryId = created!.Id
            });
            await db.SaveChangesAsync();
        });
        Assert.Equal(HttpStatusCode.Conflict, (await admin.DeleteAsync($"/api/admin/categories/{created!.Id}")).StatusCode);

        await api.ExecuteDbAsync(async db =>
        {
            await db.Products.Where(p => p.CategoryId == created.Id).ExecuteDeleteAsync();
        });
        Assert.Equal(HttpStatusCode.NoContent, (await admin.DeleteAsync($"/api/admin/categories/{created.Id}")).StatusCode);
    }

    // ---------- artykuły ----------

    [Fact]
    public async Task Admin_can_manage_lore_articles()
    {
        using var admin = await AdminClientAsync();
        var request = new AdminLoreRequest
        {
            Slug = "art-" + Guid.NewGuid().ToString("N")[..8],
            Title = "Bestiariusz",
            Section = LoreSection.World,
            Summary = "potwory",
            ContentMd = "## Wilk"
        };

        var created = await (await admin.PostAsJsonAsync("/api/admin/lore", request, ApiFixture.Json))
            .Content.ReadFromJsonAsync<AdminLoreDto>(ApiFixture.Json);

        // artykuł jest od razu widoczny publicznie
        using var visitor = api.CreateClient();
        Assert.Equal(HttpStatusCode.OK, (await visitor.GetAsync($"/api/lore/{request.Slug}")).StatusCode);

        request.Title = "Bestiariusz (rozszerzony)";
        var updated = await (await admin.PutAsJsonAsync($"/api/admin/lore/{created!.Id}", request, ApiFixture.Json))
            .Content.ReadFromJsonAsync<AdminLoreDto>(ApiFixture.Json);
        Assert.Equal("Bestiariusz (rozszerzony)", updated!.Title);

        Assert.Equal(HttpStatusCode.NoContent, (await admin.DeleteAsync($"/api/admin/lore/{created.Id}")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await visitor.GetAsync($"/api/lore/{request.Slug}")).StatusCode);
    }

    // ---------- zamówienia ----------

    [Fact]
    public async Task Cancelling_an_order_restocks_the_products()
    {
        var slug = await api.SeedProductAsync(stock: 5);
        using var shop = api.CreateClient();
        var order = await (await shop.PostAsJsonAsync("/api/orders", TestData.OrderRequest(slug, 2), ApiFixture.Json))
            .Content.ReadFromJsonAsync<OrderConfirmationDto>(ApiFixture.Json);
        Assert.Equal(3, await StockAsync(slug));
        using var admin = await AdminClientAsync();

        var cancel = await admin.PutAsJsonAsync($"/api/admin/orders/{order!.Id}/status",
            new ChangeOrderStatusRequest { Status = OrderStatus.Cancelled }, ApiFixture.Json);

        Assert.Equal(HttpStatusCode.OK, cancel.StatusCode);
        Assert.Equal(5, await StockAsync(slug));

        var again = await admin.PutAsJsonAsync($"/api/admin/orders/{order.Id}/status",
            new ChangeOrderStatusRequest { Status = OrderStatus.Paid }, ApiFixture.Json);
        Assert.Equal(HttpStatusCode.Conflict, again.StatusCode);   // anulowane zamówienie jest zamknięte
    }

    [Fact]
    public async Task Admin_can_list_and_filter_orders()
    {
        var slug = await api.SeedProductAsync(stock: 5);
        var email = $"lista-{Guid.NewGuid():N}@example.com";
        using var shop = api.CreateClient();
        await shop.PostAsJsonAsync("/api/orders", TestData.OrderRequest(slug, 1, email), ApiFixture.Json);
        using var admin = await AdminClientAsync();

        var byEmail = await admin.GetFromJsonAsync<PagedResult<AdminOrderListItemDto>>($"/api/admin/orders?search={email}", ApiFixture.Json);
        var cancelled = await admin.GetFromJsonAsync<PagedResult<AdminOrderListItemDto>>($"/api/admin/orders?search={email}&status=Cancelled", ApiFixture.Json);

        Assert.Equal(1, byEmail!.TotalCount);
        Assert.False(byEmail.Items[0].HasAccount);
        Assert.Equal(0, cancelled!.TotalCount);
    }

    [Fact]
    public async Task Dashboard_reports_revenue_without_cancelled_orders()
    {
        using var admin = await AdminClientAsync();
        var before = await admin.GetFromJsonAsync<AdminDashboardDto>("/api/admin/dashboard", ApiFixture.Json);

        var slug = await api.SeedProductAsync(price: 100m, stock: 5);
        using var shop = api.CreateClient();
        var order = await (await shop.PostAsJsonAsync("/api/orders", TestData.OrderRequest(slug, 2), ApiFixture.Json))
            .Content.ReadFromJsonAsync<OrderConfirmationDto>(ApiFixture.Json);

        var afterOrder = await admin.GetFromJsonAsync<AdminDashboardDto>("/api/admin/dashboard", ApiFixture.Json);
        await admin.PutAsJsonAsync($"/api/admin/orders/{order!.Id}/status",
            new ChangeOrderStatusRequest { Status = OrderStatus.Cancelled }, ApiFixture.Json);
        var afterCancel = await admin.GetFromJsonAsync<AdminDashboardDto>("/api/admin/dashboard", ApiFixture.Json);

        Assert.Equal(before!.Revenue + 200m, afterOrder!.Revenue);
        Assert.Equal(before.Revenue, afterCancel!.Revenue);
    }

    // ---------- materiały PDF ----------

    private static MultipartFormDataContent ResourceForm(string slug, byte[]? file, string fileName = "plik.pdf", bool published = true)
    {
        var form = new MultipartFormDataContent
        {
            { new StringContent(slug), "slug" },
            { new StringContent("Karta testowa"), "title" },
            { new StringContent("Opis materiału"), "description" },
            { new StringContent("CharacterSheet"), "type" },
            { new StringContent("1.0"), "version" },
            { new StringContent(published ? "true" : "false"), "isPublished" }
        };

        if (file is not null)
        {
            var content = new ByteArrayContent(file);
            content.Headers.ContentType = new MediaTypeHeaderValue("application/pdf");
            form.Add(content, "file", fileName);
        }
        return form;
    }

    [Fact]
    public async Task Pdf_upload_validates_the_file_and_download_counts_only_real_downloads()
    {
        using var admin = await AdminClientAsync();
        var slug = "pdf-" + Guid.NewGuid().ToString("N")[..8];

        using (var withoutFile = ResourceForm(slug, null))
            Assert.Equal(HttpStatusCode.BadRequest, (await admin.PostAsync("/api/admin/resources", withoutFile)).StatusCode);

        using (var notPdf = ResourceForm(slug, Encoding.ASCII.GetBytes("to nie jest pdf")))
            Assert.Equal(HttpStatusCode.BadRequest, (await admin.PostAsync("/api/admin/resources", notPdf)).StatusCode);

        using (var wrongExtension = ResourceForm(slug, Encoding.ASCII.GetBytes("%PDF-1.4"), "plik.txt"))
            Assert.Equal(HttpStatusCode.BadRequest, (await admin.PostAsync("/api/admin/resources", wrongExtension)).StatusCode);

        using (var valid = ResourceForm(slug, Encoding.ASCII.GetBytes("%PDF-1.4\n%testowy plik\n")))
        {
            var created = await admin.PostAsync("/api/admin/resources", valid);
            Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        }

        using var visitor = api.CreateClient();

        var inline = await visitor.GetAsync($"/api/resources/{slug}/file?inline=true");
        Assert.Equal(HttpStatusCode.OK, inline.StatusCode);
        Assert.Equal("application/pdf", inline.Content.Headers.ContentType?.MediaType);
        Assert.Null(inline.Content.Headers.ContentDisposition);                 // podgląd w przeglądarce, nie załącznik

        var download = await visitor.GetAsync($"/api/resources/{slug}/file");
        Assert.Equal(HttpStatusCode.OK, download.StatusCode);
        Assert.Equal("attachment", download.Content.Headers.ContentDisposition?.DispositionType);

        var resources = await admin.GetFromJsonAsync<List<AdminResourceDto>>("/api/admin/resources", ApiFixture.Json);
        var resource = resources!.Single(r => r.Slug == slug);
        Assert.Equal(1, resource.DownloadCount);                                 // podgląd się nie liczy
        Assert.True(resource.FileAvailable);

        Assert.Equal(HttpStatusCode.NoContent, (await admin.DeleteAsync($"/api/admin/resources/{resource.Id}")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await visitor.GetAsync($"/api/resources/{slug}/file")).StatusCode);
    }

    [Fact]
    public async Task Unpublished_resources_are_hidden_from_visitors()
    {
        using var admin = await AdminClientAsync();
        var slug = "ukryty-" + Guid.NewGuid().ToString("N")[..8];
        using var form = ResourceForm(slug, Encoding.ASCII.GetBytes("%PDF-1.4\n"), published: false);
        Assert.Equal(HttpStatusCode.Created, (await admin.PostAsync("/api/admin/resources", form)).StatusCode);

        using var visitor = api.CreateClient();

        Assert.Equal(HttpStatusCode.NotFound, (await visitor.GetAsync($"/api/resources/{slug}")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await visitor.GetAsync($"/api/resources/{slug}/file")).StatusCode);
    }
}
